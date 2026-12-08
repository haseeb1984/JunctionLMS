namespace JunctionLms.Api.Students;

public static class StudentServiceCollectionExtensions
{
    /// <summary>
    /// Registers provider-neutral student application services. The host must
    /// separately register an approved tenant-scoped IStudentStore implementation
    /// before exposing student endpoints.
    /// </summary>
    public static IServiceCollection AddStudentApplication(this IServiceCollection services)
    {
        services.AddScoped<StudentRegistrationService>();
        services.AddScoped<StudentDirectoryService>();
        return services;
    }
}
