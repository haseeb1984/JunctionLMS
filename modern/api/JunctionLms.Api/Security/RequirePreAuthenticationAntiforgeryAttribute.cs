namespace JunctionLms.Api.Security;

/// <summary>
/// Marks anonymous unsafe endpoints (such as login) that must validate an
/// antiforgery token issued before authentication.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
internal sealed class RequirePreAuthenticationAntiforgeryAttribute : Attribute
{
}
