using JunctionLms.Api.Diagnostics;

namespace JunctionLms.Api.Students;

public sealed class StudentPersistenceUnavailableException()
    : InvalidOperationException("A durable tenant-scoped student persistence adapter has not been configured.");

/// <summary>
/// Fail-closed startup adapter. It allows the API host to start for unrelated
/// routes, but every student operation returns an explicit service-unavailable
/// response until a durable tenant-scoped store is registered.
/// </summary>
internal sealed class UnconfiguredStudentStore : IStudentStore, IUnconfiguredPlatformDependency
{
    public ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken)
        => throw new StudentPersistenceUnavailableException();

    public ValueTask<IReadOnlyList<Student>> ListAsync(
        Guid tenantId, string? search, StudentStatus? status, int offset, int limit, CancellationToken cancellationToken)
        => throw new StudentPersistenceUnavailableException();

    public ValueTask<int> CountAsync(Guid tenantId, string? search, StudentStatus? status, CancellationToken cancellationToken)
        => throw new StudentPersistenceUnavailableException();

    public ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken)
        => throw new StudentPersistenceUnavailableException();

    public ValueTask<bool> UpdateAsync(Guid tenantId, Student student, CancellationToken cancellationToken)
        => throw new StudentPersistenceUnavailableException();
}

public static class StudentServiceCollectionExtensions
{
    /// <summary>
    /// Registers provider-neutral student application services. A durable,
    /// tenant-scoped IStudentStore must replace the fail-closed default before
    /// student functionality is enabled.
    /// </summary>
    public static IServiceCollection AddStudentApplication(this IServiceCollection services)
    {
        services.AddScoped<IStudentStore, UnconfiguredStudentStore>();
        services.AddScoped<StudentRegistrationService>();
        services.AddScoped<StudentDirectoryService>();
        return services;
    }
}
