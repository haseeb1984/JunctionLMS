namespace JunctionLms.Api.Students;
public sealed class StudentConcurrencyConflictException():InvalidOperationException("The student record changed during this update. Reload it and try again.");
