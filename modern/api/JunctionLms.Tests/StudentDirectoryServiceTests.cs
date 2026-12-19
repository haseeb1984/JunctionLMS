using JunctionLms.Api.Students;
using JunctionLms.Api.Tenancy;
using Microsoft.Extensions.Logging;

namespace JunctionLms.Tests;

public sealed class StudentDirectoryServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 17);
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public async Task GetAsync_UsesResolvedTenantAndDoesNotReturnAnotherTenantsStudent()
    {
        var otherTenantStudent = CreateStudent(Guid.NewGuid());
        var store = new FakeStudentStore(otherTenantStudent);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<StudentNotFoundException>(
            async () => await service.GetAsync(otherTenantStudent.Id, CancellationToken.None));

        Assert.Equal(TenantId, store.LastFindTenantId);
    }

    [Fact]
    public async Task UpdatePersonalDetailsAsync_RejectsStaleRevisionBeforeWriting()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<StudentConcurrencyConflictException>(async () =>
            await service.UpdatePersonalDetailsAsync(
                student.Id,
                new UpdateStudentPersonalDetailsCommand(
                    "Updated", "Name", new DateOnly(2011, 1, 1), null, null, student.PersistenceRevision + 1),
                CancellationToken.None));

        Assert.Equal(0, store.UpdateCalls);
    }

    [Fact]
    public async Task UpdatePersonalDetailsAsync_RejectsConcurrentWriteAtPersistenceBoundary()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student) { AdvanceRevisionBeforeNextUpdate = true };
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<StudentConcurrencyConflictException>(async () =>
            await service.UpdatePersonalDetailsAsync(
                student.Id,
                new UpdateStudentPersonalDetailsCommand(
                    "Overwritten", "Name", new DateOnly(2011, 1, 1), null, null, student.PersistenceRevision),
                CancellationToken.None));

        var persisted = store.Get(student.Id);
        Assert.Equal("Amina", persisted.FirstName);
        Assert.Equal(student.PersistenceRevision + 1, persisted.PersistenceRevision);
    }

    [Fact]
    public async Task UpdatePersonalDetailsAsync_RejectsNonPositiveRevisionAsInvalidInput()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await service.UpdatePersonalDetailsAsync(
                student.Id,
                new UpdateStudentPersonalDetailsCommand(
                    "Updated", "Name", new DateOnly(2011, 1, 1), null, null, 0),
                CancellationToken.None));

        Assert.Equal(0, store.UpdateCalls);
    }

    [Fact]
    public async Task ChangeStatusAsync_RejectsStaleRevisionBeforeWriting()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<StudentConcurrencyConflictException>(async () =>
            await service.ChangeStatusAsync(
                student.Id,
                StudentStatus.Active,
                student.PersistenceRevision + 1,
                CancellationToken.None));

        Assert.Equal(0, store.UpdateCalls);
    }

    [Fact]
    public async Task UpdatePersonalDetailsAsync_ReturnsIncrementedPersistedRevision()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        var updated = await service.UpdatePersonalDetailsAsync(
            student.Id,
            new UpdateStudentPersonalDetailsCommand(
                "Updated", "Name", new DateOnly(2011, 1, 1), null, null, student.PersistenceRevision),
            CancellationToken.None);

        Assert.Equal("Updated", updated.FirstName);
        Assert.Equal(student.PersistenceRevision + 1, updated.PersistenceRevision);
    }

    [Fact]
    public async Task ChangeStatusAsync_ReturnsIncrementedPersistedRevision()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        var updated = await service.ChangeStatusAsync(
            student.Id,
            StudentStatus.Active,
            student.PersistenceRevision,
            CancellationToken.None);

        Assert.Equal(StudentStatus.Active, updated.Status);
        Assert.Equal(student.PersistenceRevision + 1, updated.PersistenceRevision);
    }

    [Fact]
    public async Task ListAsync_UsesTenantScopeAndReturnsCountAndRequestedPage()
    {
        var student = CreateStudent(TenantId);
        var store = new FakeStudentStore(student, CreateStudent(Guid.NewGuid()));
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        var page = await service.ListAsync(
            new StudentListQuery(null, Page: 1, PageSize: 10),
            CancellationToken.None);

        Assert.Equal(TenantId, store.LastListTenantId);
        Assert.Equal(TenantId, store.LastCountTenantId);
        Assert.Single(page.Items);
        Assert.Equal(1, page.TotalCount);
        Assert.Equal(1, page.Page);
        Assert.Equal(10, page.PageSize);
    }

    [Fact]
    public async Task ListAsync_FiltersRowsAndCountByRequestedStatusWithinTenant()
    {
        var applicant = CreateStudent(TenantId);
        var active = CreateStudent(TenantId);
        active.ChangeStatus(StudentStatus.Active);
        var otherTenantApplicant = CreateStudent(Guid.NewGuid());
        var store = new FakeStudentStore(applicant, active, otherTenantApplicant);
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        var page = await service.ListAsync(
            new StudentListQuery(null, Status: StudentStatus.Active, Page: 1, PageSize: 10),
            CancellationToken.None);

        var onlyStudent = Assert.Single(page.Items);
        Assert.Equal(active.Id, onlyStudent.Id);
        Assert.Equal(1, page.TotalCount);
        Assert.Equal(StudentStatus.Active, store.LastListStatus);
        Assert.Equal(StudentStatus.Active, store.LastCountStatus);
        Assert.Equal(TenantId, store.LastListTenantId);
        Assert.Equal(TenantId, store.LastCountTenantId);
    }

    [Fact]
    public async Task ListAsync_RejectsUndefinedStatus()
    {
        var store = new FakeStudentStore();
        var service = new StudentDirectoryService(new TestTenantContext(TenantId), store);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await service.ListAsync(
                new StudentListQuery(null, Status: (StudentStatus)99),
                CancellationToken.None));
    }

    private static Student CreateStudent(Guid tenantId) => Student.Create(
        tenantId,
        Guid.NewGuid().ToString("N")[..12],
        "Amina",
        "Khan",
        new DateOnly(2012, 5, 20),
        null,
        null,
        Today);

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<int> EventIds { get; } = [];
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            EventIds.Add(eventId.Id);
            Messages.Add(formatter(state, exception));
        }
    }

    private sealed class TestTenantContext(Guid tenantId) : ITenantContext
    {
        public Guid TenantId { get; } = tenantId;
        public bool IsResolved => true;
    }

    private sealed class FakeStudentStore(params Student[] students) : IStudentStore
    {
        private readonly Dictionary<Guid, Student> _students = students.ToDictionary(x => x.Id);
        public Guid? LastFindTenantId { get; private set; }
        public Guid? LastListTenantId { get; private set; }
        public Guid? LastCountTenantId { get; private set; }
        public int UpdateCalls { get; private set; }
        public bool AdvanceRevisionBeforeNextUpdate { get; set; }
        public StudentStatus? LastListStatus { get; private set; }
        public StudentStatus? LastCountStatus { get; private set; }

        public ValueTask<Student?> FindByIdAsync(Guid tenantId, Guid studentId, CancellationToken cancellationToken)
        {
            LastFindTenantId = tenantId;
            _students.TryGetValue(studentId, out var student);
            return ValueTask.FromResult(student?.TenantId == tenantId ? Clone(student) : null);
        }

        public ValueTask<IReadOnlyList<Student>> ListAsync(Guid tenantId, string? search, StudentStatus? status, int offset, int limit, CancellationToken cancellationToken)
        {
            LastListTenantId = tenantId;
            LastListStatus = status;
            IReadOnlyList<Student> result = _students.Values
                .Where(x => x.TenantId == tenantId && (status is null || x.Status == status))
                .OrderBy(x => x.AdmissionNumber)
                .Skip(offset)
                .Take(limit)
                .ToArray();
            return ValueTask.FromResult(result);
        }

        public ValueTask<int> CountAsync(Guid tenantId, string? search, StudentStatus? status, CancellationToken cancellationToken)
        {
            LastCountTenantId = tenantId;
            LastCountStatus = status;
            return ValueTask.FromResult(_students.Values.Count(x => x.TenantId == tenantId && (status is null || x.Status == status)));
        }

        public ValueTask<bool> TryAddAsync(Student student, CancellationToken cancellationToken)
        {
            if (!_students.TryAdd(student.Id, student))
                return ValueTask.FromResult(false);
            return ValueTask.FromResult(true);
        }

        public ValueTask<bool> UpdateAsync(Guid tenantId, Student student, CancellationToken cancellationToken)
        {
            UpdateCalls++;
            if (!_students.TryGetValue(student.Id, out var existing) || existing.TenantId != tenantId)
                return ValueTask.FromResult(false);

            if (AdvanceRevisionBeforeNextUpdate)
            {
                AdvanceRevisionBeforeNextUpdate = false;
                _students[student.Id] = Clone(existing, existing.PersistenceRevision + 1);
                existing = _students[student.Id];
            }

            if (existing.PersistenceRevision != student.PersistenceRevision)
                throw new StudentConcurrencyConflictException();

            _students[student.Id] = Clone(student, student.PersistenceRevision + 1);
            return ValueTask.FromResult(true);
        }

        public Student Get(Guid studentId) => Clone(_students[studentId]);

        private static Student Clone(Student student, int? revision = null) => Student.Rehydrate(
            student.Id,
            student.TenantId,
            student.AdmissionNumber,
            student.FirstName,
            student.LastName,
            student.DateOfBirth,
            student.GuardianName,
            student.GuardianPhone,
            student.Status,
            student.CreatedAtUtc,
            revision ?? student.PersistenceRevision);
    }
}
