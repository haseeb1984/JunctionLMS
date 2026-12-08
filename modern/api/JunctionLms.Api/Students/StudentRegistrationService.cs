using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Students;

public sealed record RegisterStudentCommand(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone);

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

        var admissionNumber = command.AdmissionNumber?.Trim();
        if (string.IsNullOrWhiteSpace(admissionNumber))
            throw new ArgumentException("An admission number is required.", nameof(command));

        if (await studentStore.AdmissionNumberExistsAsync(
                tenantContext.TenantId,
                admissionNumber,
                cancellationToken))
        {
            throw new InvalidOperationException("This admission number is already in use for the tenant.");
        }

        var student = Student.Create(
            tenantContext.TenantId,
            admissionNumber,
            command.FirstName,
            command.LastName,
            command.DateOfBirth,
            command.GuardianName,
            command.GuardianPhone,
            DateOnly.FromDateTime(DateTime.UtcNow));

        await studentStore.AddAsync(student, cancellationToken);
        return student;
    }
}
