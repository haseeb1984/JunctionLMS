using JunctionLms.Api.Students;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace JunctionLms.MySqlMicrotingCompatibility;

/// <summary>
/// Concrete EF Core store exercised only by the isolated Microting compatibility
/// harness. Production DI deliberately does not reference this project/provider.
/// </summary>
public sealed class MySqlStudentStore(CompatibilityDbContext db) : IStudentStore
{
    public async ValueTask<Student?> FindByIdAsync(
        Guid tenantId,
        Guid studentId,
        CancellationToken cancellationToken)
    {
        var record = await db.Students.AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.TenantId == tenantId && item.Id == studentId,
                cancellationToken);

        return record?.ToDomain();
    }

    public async ValueTask<IReadOnlyList<Student>> ListAsync(
        Guid tenantId,
        string? search,
        StudentStatus? status,
        int offset,
        int limit,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("A tenant is required.", nameof(tenantId));
        if (offset < 0 || limit is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(limit));

        var query = db.Students.AsNoTracking().Where(item => item.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(item =>
                item.AdmissionNumber.Contains(term) ||
                item.FirstName.Contains(term) ||
                item.LastName.Contains(term));
        }

        if (status is { } selectedStatus)
            query = query.Where(item => item.Status == selectedStatus);

        var rows = await query
            .OrderBy(item => item.NormalizedAdmissionNumber)
            .ThenBy(item => item.Id)
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return rows.Select(item => item.ToDomain()).ToArray();
    }

    public async ValueTask<int> CountAsync(
        Guid tenantId,
        string? search,
        StudentStatus? status,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("A tenant is required.", nameof(tenantId));

        var query = db.Students.AsNoTracking().Where(item => item.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(item =>
                item.AdmissionNumber.Contains(term) ||
                item.FirstName.Contains(term) ||
                item.LastName.Contains(term));
        }

        if (status is { } selectedStatus)
            query = query.Where(item => item.Status == selectedStatus);

        return await query.CountAsync(cancellationToken);
    }

    public async ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(student);
        var record = StudentRecord.From(student);
        db.Students.Add(record);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            db.Entry(record).State = EntityState.Detached;

            // A MySQL duplicate-key error can come from either the tenant-scoped
            // admission-number index or the primary key. Only translate it to a
            // registration conflict when the requested admission number exists.
            var admissionNumberExists = await db.Students
                .AsNoTracking()
                .AnyAsync(
                    item => item.TenantId == student.TenantId &&
                            item.NormalizedAdmissionNumber == record.NormalizedAdmissionNumber,
                    cancellationToken);

            if (admissionNumberExists)
                return false;

            throw;
        }
    }

    public async ValueTask<bool> UpdateAsync(
        Guid tenantId,
        Student student,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (tenantId == Guid.Empty || student.TenantId != tenantId)
            return false;

        var record = await db.Students.SingleOrDefaultAsync(
            item => item.TenantId == tenantId && item.Id == student.Id,
            cancellationToken);
        if (record is null)
            return false;

        // Preserve the revision observed by the application service's earlier read.
        // Re-querying the row above must not silently turn a stale update into last-write-wins.
        db.Entry(record).Property(item => item.Revision).OriginalValue = student.PersistenceRevision;
        record.FirstName = student.FirstName;
        record.LastName = student.LastName;
        record.DateOfBirth = student.DateOfBirth;
        record.GuardianName = student.GuardianName;
        record.GuardianPhone = student.GuardianPhone;
        record.Status = student.Status;
        record.Revision = checked(student.PersistenceRevision + 1);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new StudentConcurrencyConflictException();
        }
    }

    private static bool IsDuplicateKey(DbUpdateException exception)
        => exception.InnerException is MySqlException { Number: 1062 };
}
