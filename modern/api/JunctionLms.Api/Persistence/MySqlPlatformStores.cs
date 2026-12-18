using JunctionLms.Api.Modules;
using JunctionLms.Api.Students;
using JunctionLms.Api.Tenancy;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace JunctionLms.Api.Persistence;

public sealed class MySqlPlatformStores(PlatformDbContext db) :
    IStudentStore, ITenantMembershipStore, ITenantModuleEntitlementStore
{
    public async ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken)
    {
        var row = await db.Students.AsNoTracking().SingleOrDefaultAsync(
            x => x.TenantId == tenantId && x.Id == studentId, cancellationToken);
        return row?.ToDomain();
    }

    public async ValueTask<IReadOnlyList<Student>> ListAsync(
        Guid tenantId, string? search, StudentStatus? status, int offset, int limit, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(tenantId));
        if (offset < 0 || limit is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(limit));
        var query = FilterStudents(tenantId, search, status);
        var rows = await query.OrderBy(x => x.NormalizedAdmissionNumber).ThenBy(x => x.Id)
            .Skip(offset).Take(limit).ToListAsync(cancellationToken);
        return rows.Select(x => x.ToDomain()).ToArray();
    }

    public ValueTask<int> CountAsync(Guid tenantId, string? search, StudentStatus? status, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(tenantId));
        return new ValueTask<int>(FilterStudents(tenantId, search, status).CountAsync(cancellationToken));
    }

    private IQueryable<PersistedStudent> FilterStudents(Guid tenantId, string? search, StudentStatus? status)
    {
        var query = db.Students.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.AdmissionNumber.Contains(term) ||
                x.FirstName.Contains(term) || x.LastName.Contains(term));
        }
        if (status is { } selected) query = query.Where(x => x.Status == selected);
        return query;
    }

    public async ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(student);
        var row = PersistedStudent.From(student);
        db.Students.Add(row);
        try { await db.SaveChangesAsync(cancellationToken); return true; }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        {
            db.Entry(row).State = EntityState.Detached;
            if (await db.Students.AsNoTracking().AnyAsync(x =>
                x.TenantId == student.TenantId && x.NormalizedAdmissionNumber == row.NormalizedAdmissionNumber,
                cancellationToken)) return false;
            throw;
        }
    }

    public async ValueTask<bool> UpdateAsync(Guid tenantId, Student student, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (tenantId == Guid.Empty || student.TenantId != tenantId) return false;
        var row = await db.Students.SingleOrDefaultAsync(
            x => x.TenantId == tenantId && x.Id == student.Id, cancellationToken);
        if (row is null) return false;
        db.Entry(row).Property(x => x.Revision).OriginalValue = student.PersistenceRevision;
        row.FirstName = student.FirstName;
        row.LastName = student.LastName;
        row.DateOfBirth = student.DateOfBirth;
        row.GuardianName = student.GuardianName;
        row.GuardianPhone = student.GuardianPhone;
        row.Status = student.Status;
        row.Revision = checked(student.PersistenceRevision + 1);
        try { await db.SaveChangesAsync(cancellationToken); return true; }
        catch (DbUpdateConcurrencyException) { throw new StudentConcurrencyConflictException(); }
    }

    public ValueTask<bool> IsActiveMemberAsync(string userId, Guid tenantId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId) || tenantId == Guid.Empty) return ValueTask.FromResult(false);
        return new ValueTask<bool>(db.TenantMemberships.AsNoTracking().AnyAsync(
            x => x.UserId == userId && x.TenantId == tenantId && x.IsActive, cancellationToken));
    }

    public ValueTask<bool> IsEnabledAsync(Guid tenantId, string moduleKey, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty || string.IsNullOrWhiteSpace(moduleKey)) return ValueTask.FromResult(false);
        var normalizedKey = moduleKey.Trim().ToLowerInvariant();
        return new ValueTask<bool>(db.ModuleEntitlements.AsNoTracking().AnyAsync(
            x => x.TenantId == tenantId && x.ModuleKey == normalizedKey && x.IsEnabled, cancellationToken));
    }
}
