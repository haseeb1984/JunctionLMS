namespace JunctionLms.Api.Students;

/// <summary>
/// Tenant-scoped persistence boundary for student records. Every implementation
/// must constrain all reads and writes by tenantId. Admission number uniqueness
/// must be enforced atomically by the backing store within each tenant.
/// </summary>
public interface IStudentStore
{
    ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<Student>> ListAsync(
        Guid tenantId,
        string? search,
        StudentStatus? status,
        int offset,
        int limit,
        CancellationToken cancellationToken);

    ValueTask<int> CountAsync(Guid tenantId, string? search, StudentStatus? status, CancellationToken cancellationToken);

    ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken);

    /// <summary>Persists changes only when the stored record belongs to tenantId.</summary>
    ValueTask<bool> UpdateAsync(Guid tenantId, Student student, CancellationToken cancellationToken);
}
