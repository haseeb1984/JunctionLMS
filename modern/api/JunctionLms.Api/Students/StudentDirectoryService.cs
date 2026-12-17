using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Students;

public sealed record UpdateStudentPersonalDetailsCommand(
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone,
    int ExpectedRevision);

public sealed record StudentListQuery(string? Search, StudentStatus? Status = null, int Page = 1, int PageSize = 25);

public sealed record StudentPage(
    IReadOnlyList<Student> Items,
    int Page,
    int PageSize,
    int TotalCount);

public sealed class StudentNotFoundException(Guid studentId)
    : KeyNotFoundException($"Student '{studentId}' was not found.");

public sealed class StudentConcurrencyConflictException()
    : InvalidOperationException("The student record changed during this update. Reload it and try again.");

public sealed class StudentDirectoryService(
    ITenantContext tenantContext,
    IStudentStore studentStore,
    ILogger<StudentDirectoryService>? logger = null)
{
    private Guid TenantId
    {
        get
        {
            if (!tenantContext.IsResolved || tenantContext.TenantId == Guid.Empty)
                throw new InvalidOperationException("A verified tenant context is required.");

            return tenantContext.TenantId;
        }
    }

    public async ValueTask<Student> GetAsync(Guid studentId, CancellationToken cancellationToken)
    {
        ValidateStudentId(studentId);

        return await studentStore.FindByIdAsync(TenantId, studentId, cancellationToken)
            ?? throw new StudentNotFoundException(studentId);
    }

    public async ValueTask<StudentPage> ListAsync(
        StudentListQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.Status is { } status && !Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(query), "Student status is invalid.");

        if (query.Page < 1)
            throw new ArgumentOutOfRangeException(nameof(query), "Page must be at least 1.");
        if (query.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(query), "Page size must be between 1 and 100.");

        var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim();
        if (search?.Length > 120)
            throw new ArgumentOutOfRangeException(nameof(query), "Search cannot exceed 120 characters.");

        if (query.Page - 1 > int.MaxValue / query.PageSize)
            throw new ArgumentOutOfRangeException(nameof(query), "The requested page is outside the supported range.");

        var offset = (query.Page - 1) * query.PageSize;
        var tenantId = TenantId;
        var totalCount = await studentStore.CountAsync(tenantId, search, query.Status, cancellationToken);
        var items = await studentStore.ListAsync(
            tenantId,
            search,
            query.Status,
            offset,
            query.PageSize,
            cancellationToken);

        return new StudentPage(items, query.Page, query.PageSize, totalCount);
    }

    public async ValueTask<Student> UpdatePersonalDetailsAsync(
        Guid studentId,
        UpdateStudentPersonalDetailsCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        ValidateStudentId(studentId);

        var tenantId = TenantId;
        var student = await studentStore.FindByIdAsync(tenantId, studentId, cancellationToken)
            ?? throw new StudentNotFoundException(studentId);
        if (command.ExpectedRevision < 1)
            throw new ArgumentOutOfRangeException(nameof(command), "Expected revision must be a positive integer.");
        if (student.PersistenceRevision != command.ExpectedRevision)
            throw new StudentConcurrencyConflictException();

        student.UpdatePersonalDetails(
            command.FirstName,
            command.LastName,
            command.DateOfBirth,
            command.GuardianName,
            command.GuardianPhone,
            DateOnly.FromDateTime(DateTime.UtcNow));

        if (!await studentStore.UpdateAsync(tenantId, student, cancellationToken))
            throw new StudentNotFoundException(studentId);

        logger?.LogInformation(new EventId(4103, "StudentPersonalDetailsUpdated"),
            "Student personal details updated. TenantId={TenantId} StudentId={StudentId} Revision={Revision}",
            tenantId, studentId, checked(command.ExpectedRevision + 1));

        // Return the persisted aggregate so clients receive the incremented revision.
        return await studentStore.FindByIdAsync(tenantId, studentId, cancellationToken)
            ?? throw new StudentNotFoundException(studentId);
    }

    public async ValueTask<Student> ChangeStatusAsync(
        Guid studentId,
        StudentStatus status,
        int expectedRevision,
        CancellationToken cancellationToken)
    {
        ValidateStudentId(studentId);

        var tenantId = TenantId;
        var student = await studentStore.FindByIdAsync(tenantId, studentId, cancellationToken)
            ?? throw new StudentNotFoundException(studentId);
        if (expectedRevision < 1)
            throw new ArgumentOutOfRangeException(nameof(expectedRevision), "Expected revision must be a positive integer.");
        if (student.PersistenceRevision != expectedRevision)
            throw new StudentConcurrencyConflictException();

        student.ChangeStatus(status);

        if (!await studentStore.UpdateAsync(tenantId, student, cancellationToken))
            throw new StudentNotFoundException(studentId);

        logger?.LogInformation(new EventId(4104, "StudentStatusChanged"),
            "Student status changed. TenantId={TenantId} StudentId={StudentId} Status={Status} Revision={Revision}",
            tenantId, studentId, student.Status, checked(expectedRevision + 1));

        // Return the persisted aggregate so clients receive the incremented revision.
        return await studentStore.FindByIdAsync(tenantId, studentId, cancellationToken)
            ?? throw new StudentNotFoundException(studentId);
    }

    private static void ValidateStudentId(Guid studentId)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("A student identifier is required.", nameof(studentId));
    }
}
