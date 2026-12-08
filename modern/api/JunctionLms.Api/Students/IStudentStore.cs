namespace JunctionLms.Api.Students;

/// <summary>
/// Tenant-scoped persistence boundary for student records. Implementations must
/// constrain every read/write by tenantId. TryAddAsync must enforce the
/// (tenantId, normalized admission number) uniqueness rule atomically in storage.
/// </summary>
public interface IStudentStore
{
    ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken);

    /// <summary>
    /// Atomically inserts the student, returning false when its admission number
    /// is already assigned within the same tenant.
    /// </summary>
    ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken);
}
