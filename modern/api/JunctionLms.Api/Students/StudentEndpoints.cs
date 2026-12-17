using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Students;

public sealed record StudentResponse(
    Guid Id,
    string AdmissionNumber,
    string FirstName,
    string LastName,
    string FullName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone,
    StudentStatus Status,
    DateTimeOffset CreatedAtUtc,
    int Revision)
{
    public static StudentResponse From(Student student) => new(
        student.Id,
        student.AdmissionNumber,
        student.FirstName,
        student.LastName,
        student.FullName,
        student.DateOfBirth,
        student.GuardianName,
        student.GuardianPhone,
        student.Status,
        student.CreatedAtUtc,
        student.PersistenceRevision);
}

public sealed record RegisterStudentRequest(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone);

public sealed record UpdateStudentRequest(
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? GuardianName,
    string? GuardianPhone,
    int ExpectedRevision);

public sealed record ChangeStudentStatusRequest(StudentStatus Status, int ExpectedRevision);

/// <summary>
/// Tenant- and entitlement-protected HTTP surface for the Students module.
/// The host must register a durable, tenant-scoped IStudentStore before these
/// routes can be used; no in-memory or allow-all fallback is provided.
/// </summary>
public static class StudentEndpoints
{
    public static IEndpointRouteBuilder MapStudentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/students")
            .WithTags("Students")
            .WithMetadata(new RequireTenantAttribute(), new RequireModuleAttribute("students"))
            .AddEndpointFilter(TranslateStudentExceptions);

        group.MapPost("/", async (
            RegisterStudentRequest request,
            StudentRegistrationService service,
            CancellationToken cancellationToken) =>
        {
            var student = await service.RegisterAsync(
                new RegisterStudentCommand(
                    request.AdmissionNumber,
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.GuardianName,
                    request.GuardianPhone),
                cancellationToken);

            return Results.Created($"/api/students/{student.Id}", StudentResponse.From(student));
        })
        .WithName("RegisterStudent");

        group.MapGet("/", async (
            string? search,
            StudentStatus? status,
            int? page,
            int? pageSize,
            StudentDirectoryService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ListAsync(
                new StudentListQuery(search, status, page ?? 1, pageSize ?? 25),
                cancellationToken);

            return Results.Ok(new
            {
                items = result.Items.Select(StudentResponse.From),
                result.Page,
                result.PageSize,
                result.TotalCount
            });
        })
        .WithName("ListStudents");

        group.MapGet("/{studentId:guid}", async (
            Guid studentId,
            StudentDirectoryService service,
            CancellationToken cancellationToken) =>
        {
            var student = await service.GetAsync(studentId, cancellationToken);
            return Results.Ok(StudentResponse.From(student));
        })
        .WithName("GetStudent");

        group.MapPut("/{studentId:guid}", async (
            Guid studentId,
            UpdateStudentRequest request,
            StudentDirectoryService service,
            CancellationToken cancellationToken) =>
        {
            var student = await service.UpdatePersonalDetailsAsync(
                studentId,
                new UpdateStudentPersonalDetailsCommand(
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.GuardianName,
                    request.GuardianPhone,
                    request.ExpectedRevision),
                cancellationToken);

            return Results.Ok(StudentResponse.From(student));
        })
        .WithName("UpdateStudent");

        group.MapPatch("/{studentId:guid}/status", async (
            Guid studentId,
            ChangeStudentStatusRequest request,
            StudentDirectoryService service,
            CancellationToken cancellationToken) =>
        {
            var student = await service.ChangeStatusAsync(
                studentId,
                request.Status,
                request.ExpectedRevision,
                cancellationToken);

            return Results.Ok(StudentResponse.From(student));
        })
        .WithName("ChangeStudentStatus");

        return endpoints;
    }

    private static async ValueTask<object?> TranslateStudentExceptions(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (StudentPersistenceUnavailableException)
        {
            return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Student persistence is not configured.");
        }
        catch (StudentAdmissionNumberConflictException)
        {
            return Results.Conflict(new { error = "admission_number_in_use" });
        }
        catch (StudentConcurrencyConflictException)
        {
            return Results.Conflict(new { error = "student_changed_reload_and_retry" });
        }
        catch (StudentNotFoundException)
        {
            return Results.NotFound(new { error = "student_not_found" });
        }
        catch (ArgumentException)
        {
            return Results.BadRequest(new { error = "invalid_student_request" });
        }
        catch (StudentStatusTransitionException exception)
        {
            return Results.BadRequest(new { error = "invalid_student_operation", detail = exception.Message });
        }
    }
}
