using JunctionLms.Api.Students;

namespace JunctionLms.MySqlMicrotingCompatibility;

/// <summary>Persistence-only row; never accepts tenant identity from an HTTP request.</summary>
public sealed class StudentRecord
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public required string AdmissionNumber { get; set; }
    public required string NormalizedAdmissionNumber { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string? GuardianName { get; set; }
    public string? GuardianPhone { get; set; }
    public StudentStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int Revision { get; set; }

    public static StudentRecord From(Student student) => new()
    {
        Id = student.Id,
        TenantId = student.TenantId,
        AdmissionNumber = student.AdmissionNumber,
        NormalizedAdmissionNumber = NormalizeAdmissionNumber(student.AdmissionNumber),
        FirstName = student.FirstName,
        LastName = student.LastName,
        DateOfBirth = student.DateOfBirth,
        GuardianName = student.GuardianName,
        GuardianPhone = student.GuardianPhone,
        Status = student.Status,
        CreatedAtUtc = student.CreatedAtUtc.UtcDateTime,
        Revision = student.PersistenceRevision
    };

    public Student ToDomain() => Student.Rehydrate(
        Id,
        TenantId,
        AdmissionNumber,
        FirstName,
        LastName,
        DateOfBirth,
        GuardianName,
        GuardianPhone,
        Status,
        new DateTimeOffset(DateTime.SpecifyKind(CreatedAtUtc, DateTimeKind.Utc)),
        Revision);

    public static string NormalizeAdmissionNumber(string admissionNumber)
        => admissionNumber.Trim().ToUpperInvariant();
}
