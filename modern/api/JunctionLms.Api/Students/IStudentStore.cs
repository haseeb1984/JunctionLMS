namespace JunctionLms.Api.Students;

/// <summary>
/// Tenant-scoped persistence boundary for student records. Implementations must
/// constrain every read/write by tenantId; callers must pass the resolved tenant.
/// </summary>
public interface IStudentStore
{
    ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken);

    ValueTask<bool> AdmissionNumberExistsAsync(
        Guid tenantId,
        string admissionNumber,
        CancellationToken cancellationToken);

    ValueTask AddAsync(Student student, CancellationToken cancellationToken);
}
