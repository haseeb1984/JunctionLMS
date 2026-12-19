using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Students;

public sealed record RegisterStudentCommand(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone);

public sealed class StudentAdmissionNumberConflictException()
    : InvalidOperationException("This admission number is already in use for the tenant.");

public sealed class StudentRegistrationService(
    ITenantContext tenantContext,
    IStudentStore studentStore,
    ILogger<StudentRegistrationService>? logger = null)
{
    public async ValueTask<Student> RegisterAsync(
        RegisterStudentCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!tenantContext.IsResolved || tenantContext.TenantId == Guid.Empty)
            throw new InvalidOperationException("A verified tenant context is required.");

        var student = Student.Create(
            tenantContext.TenantId,
            command.AdmissionNumber,
            command.FirstName,
            command.LastName,
            command.DateOfBirth,
            command.GuardianName,
            command.GuardianPhone,
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Uniqueness must be enforced by the storage operation itself, not by
        // a separate read-before-write check that races under concurrent requests.
        if (!await studentStore.TryAddAsync(student, cancellationToken))
        {
            logger?.LogWarning(new EventId(4102, "StudentAdmissionNumberConflict"),
                "Student registration rejected because the admission number is already in use. TenantId={TenantId}",
                student.TenantId);
            throw new StudentAdmissionNumberConflictException();
        }

        logger?.LogInformation(new EventId(4101, "StudentRegistered"),
            "Student registered. TenantId={TenantId} StudentId={StudentId} Status={Status}",
            student.TenantId, student.Id, student.Status);
        return student;
    }
}
