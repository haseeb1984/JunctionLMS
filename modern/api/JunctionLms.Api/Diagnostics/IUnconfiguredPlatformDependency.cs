namespace JunctionLms.Api.Diagnostics;

/// <summary>
/// Marker for a deliberately fail-closed adapter that keeps a platform capability
/// unavailable until an authoritative implementation is registered.
/// </summary>
internal interface IUnconfiguredPlatformDependency
{
}
