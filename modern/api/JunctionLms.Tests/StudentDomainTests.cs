using JunctionLms.Api.Students;

namespace JunctionLms.Tests;

public sealed class StudentDomainTests
{
    private static readonly DateOnly Today = new(2026, 12, 17);
    private static readonly DateOnly ValidBirthDate = new(2012, 5, 20);

    [Fact]
    public void UpdatePersonalDetails_DoesNotPartiallyMutateWhenOptionalFieldIsInvalid()
    {
        var student = CreateStudent();

        Assert.Throws<ArgumentOutOfRangeException>(() => student.UpdatePersonalDetails(
            "Changed",
            "Name",
            new DateOnly(2011, 6, 21),
            "Guardian",
            new string('1', 33),
            Today));

        Assert.Equal("Amina", student.FirstName);
        Assert.Equal("Khan", student.LastName);
        Assert.Equal(ValidBirthDate, student.DateOfBirth);
        Assert.Equal("Parent", student.GuardianName);
        Assert.Equal("03001234567", student.GuardianPhone);
    }

    [Fact]
    public void UpdatePersonalDetails_RejectsSentinelBirthDateWithoutMutation()
    {
        var student = CreateStudent();

        Assert.Throws<ArgumentOutOfRangeException>(() => student.UpdatePersonalDetails(
            "Changed",
            "Name",
            DateOnly.MinValue,
            null,
            null,
            Today));

        Assert.Equal("Amina", student.FirstName);
        Assert.Equal(ValidBirthDate, student.DateOfBirth);
    }

    [Fact]
    public void Rehydrate_RejectsSentinelBirthDate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Student.Rehydrate(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ADM-001",
            "Amina",
            "Khan",
            DateOnly.MinValue,
            null,
            null,
            StudentStatus.Applicant,
            new DateTimeOffset(2026, 12, 17, 0, 0, 0, TimeSpan.Zero),
            1));
    }

    [Fact]
    public void StatusTransition_RejectsSkippingApplicantApproval()
    {
        var student = CreateStudent();

        Assert.Throws<StudentStatusTransitionException>(
            () => student.ChangeStatus(StudentStatus.Graduated));

        Assert.Equal(StudentStatus.Applicant, student.Status);
    }

    [Fact]
    public void StatusTransition_AllowsApplicantActivationAndActiveGraduation()
    {
        var student = CreateStudent();

        student.ChangeStatus(StudentStatus.Active);
        student.ChangeStatus(StudentStatus.Graduated);

        Assert.Equal(StudentStatus.Graduated, student.Status);
    }

    private static Student CreateStudent() => Student.Create(
        Guid.NewGuid(),
        "ADM-001",
        "Amina",
        "Khan",
        ValidBirthDate,
        "Parent",
        "03001234567",
        Today);
}
