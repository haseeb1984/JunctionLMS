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
    IStudentStore studentStore)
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
            throw new StudentAdmissionNumberConflictException();

        return student;
    }
}
