namespace JunctionLms.Api.Students;

/// <summary>
/// Provider-neutral student aggregate. Tenant ownership is immutable and must be
/// supplied only from the resolved request tenant context by application services.
/// Persistence mappings belong in the infrastructure layer, not this domain type.
/// </summary>
public sealed class Student
{
    private Student(
        Guid id,
        Guid tenantId,
        string admissionNumber,
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string? guardianName,
        string? guardianPhone,
        StudentStatus status,
        DateTimeOffset createdAtUtc,
        int persistenceRevision)
    {
        Id = id;
        TenantId = tenantId;
        AdmissionNumber = admissionNumber;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        GuardianName = guardianName;
        GuardianPhone = guardianPhone;
        Status = status;
        CreatedAtUtc = createdAtUtc;
        PersistenceRevision = persistenceRevision;
    }

    public Guid Id { get; }
    public Guid TenantId { get; }
    public string AdmissionNumber { get; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public string? GuardianName { get; private set; }
    public string? GuardianPhone { get; private set; }
    public StudentStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; }
    public int PersistenceRevision { get; }

    public string FullName => string.Concat(FirstName, " ", LastName);

    /// <summary>Rehydrates a previously validated aggregate from its durable record.</summary>
    public static Student Rehydrate(
        Guid id,
        Guid tenantId,
        string admissionNumber,
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string? guardianName,
        string? guardianPhone,
        StudentStatus status,
        DateTimeOffset createdAtUtc,
        int persistenceRevision)
    {
        if (id == Guid.Empty || tenantId == Guid.Empty)
            throw new ArgumentException("Persisted student and tenant identifiers must be non-empty.");
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (createdAtUtc == default)
            throw new ArgumentOutOfRangeException(nameof(createdAtUtc));
        ValidateDateOfBirth(dateOfBirth, DateOnly.FromDateTime(DateTime.UtcNow));
        if (persistenceRevision < 1)
            throw new ArgumentOutOfRangeException(nameof(persistenceRevision));

        return new Student(
            id,
            tenantId,
            Required(admissionNumber, 32, nameof(admissionNumber)),
            Required(firstName, 80, nameof(firstName)),
            Required(lastName, 80, nameof(lastName)),
            dateOfBirth,
            Optional(guardianName, 120, nameof(guardianName)),
            Optional(guardianPhone, 32, nameof(guardianPhone)),
            status,
            createdAtUtc.ToUniversalTime(),
            persistenceRevision);
    }

    public static Student Create(
        Guid tenantId,
        string admissionNumber,
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string? guardianName,
        string? guardianPhone,
        DateOnly today)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("A tenant is required.", nameof(tenantId));

        var normalizedAdmissionNumber = Required(admissionNumber, 32, nameof(admissionNumber));
        var normalizedFirstName = Required(firstName, 80, nameof(firstName));
        var normalizedLastName = Required(lastName, 80, nameof(lastName));

        ValidateDateOfBirth(dateOfBirth, today);

        var normalizedGuardianName = Optional(guardianName, 120, nameof(guardianName));
        var normalizedGuardianPhone = Optional(guardianPhone, 32, nameof(guardianPhone));

        return new Student(
            Guid.NewGuid(),
            tenantId,
            normalizedAdmissionNumber,
            normalizedFirstName,
            normalizedLastName,
            dateOfBirth,
            normalizedGuardianName,
            normalizedGuardianPhone,
            StudentStatus.Applicant,
            DateTimeOffset.UtcNow,
            1);
    }

    public void UpdatePersonalDetails(
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string? guardianName,
        string? guardianPhone,
        DateOnly today)
    {
        if (dateOfBirth >= today)
            throw new ArgumentOutOfRangeException(nameof(dateOfBirth), "Date of birth must be in the past.");

        // Validate the complete change before mutating the aggregate. If any
        // optional field is invalid, the existing in-memory entity stays unchanged.
        var normalizedFirstName = Required(firstName, 80, nameof(firstName));
        var normalizedLastName = Required(lastName, 80, nameof(lastName));
        var normalizedGuardianName = Optional(guardianName, 120, nameof(guardianName));
        var normalizedGuardianPhone = Optional(guardianPhone, 32, nameof(guardianPhone));

        FirstName = normalizedFirstName;
        LastName = normalizedLastName;
        DateOfBirth = dateOfBirth;
        GuardianName = normalizedGuardianName;
        GuardianPhone = normalizedGuardianPhone;
    }

    public void ChangeStatus(StudentStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        var allowed = (Status, status) switch
        {
            (StudentStatus.Applicant, StudentStatus.Active or StudentStatus.Withdrawn) => true,
            (StudentStatus.Active, StudentStatus.Withdrawn or StudentStatus.Graduated) => true,
            _ => false
        };

        if (!allowed)
            throw new StudentStatusTransitionException(Status, status);

        Status = status;
    }

    private static void ValidateDateOfBirth(DateOnly dateOfBirth, DateOnly today)
    {
        if (dateOfBirth == DateOnly.MinValue || dateOfBirth >= today)
            throw new ArgumentOutOfRangeException(nameof(dateOfBirth), "Date of birth must be a valid date in the past.");
    }

    private static string Required(string? value, int maxLength, string parameterName)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
            throw new ArgumentException("A value is required.", parameterName);
        if (normalized.Length > maxLength)
            throw new ArgumentOutOfRangeException(parameterName, $"Value cannot exceed {maxLength} characters.");
        return normalized;
    }

    private static string? Optional(string? value, int maxLength, string parameterName)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (normalized?.Length > maxLength)
            throw new ArgumentOutOfRangeException(parameterName, $"Value cannot exceed {maxLength} characters.");
        return normalized;
    }
}

public sealed class StudentStatusTransitionException(StudentStatus current, StudentStatus requested)
    : InvalidOperationException($"The student status cannot change from {current} to {requested}.");
