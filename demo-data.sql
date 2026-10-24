/*
    Junction LMS demo data (development/demo databases only)
    -------------------------------------------------------
    Run this AFTER restoring the repository's original "db script.sql"
    into an isolated demo database. NEVER run against production.
    This script is additive and idempotent for its JXN-DEMO markers.
    It intentionally does not create or change login credentials.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @TeacherId INT;
    DECLARE @ClassId INT;
    DECLARE @SectionId INT;
    DECLARE @SessionYearId INT;
    DECLARE @SubjectTypeId INT;
    DECLARE @StudentId INT;
    DECLARE @ExamGradeId INT;
    DECLARE @ExamTermId INT;
    DECLARE @MathSubjectId INT;
    DECLARE @EnglishSubjectId INT;

    SELECT TOP (1) @ClassId = Id, @TeacherId = TeacherId
    FROM dbo.Classes
    ORDER BY Id;

    SELECT TOP (1) @SectionId = Id
    FROM dbo.Section
    WHERE ClassId = @ClassId
    ORDER BY Id;

    SELECT TOP (1) @SessionYearId = Id
    FROM dbo.SessionYear
    WHERE IsRunning = 1
    ORDER BY Id;

    SELECT TOP (1) @SubjectTypeId = Id FROM dbo.SubjectType ORDER BY Id;
    SELECT TOP (1) @StudentId = Id FROM dbo.Student WHERE ClassId = @ClassId ORDER BY Id;
    SELECT TOP (1) @ExamGradeId = Id FROM dbo.ExamGrade ORDER BY Id;

    IF @ClassId IS NULL OR @TeacherId IS NULL OR @SectionId IS NULL
       OR @SessionYearId IS NULL OR @SubjectTypeId IS NULL
       OR @StudentId IS NULL OR @ExamGradeId IS NULL
    BEGIN
        THROW 51000, 'Demo prerequisites are missing. Restore the base demo database first.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Subject WHERE SubjectCode = N'JXN-DEMO-MATH')
    BEGIN
        INSERT dbo.Subject
            (SubjectName, SubjectCode, AuthorName, SubjectTypeId, ClassId, TeacherId,
             PassMark, FullMark, Note, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (N'Demo Mathematics', N'JXN-DEMO-MATH', N'Junction LMS Demo',
             @SubjectTypeId, @ClassId, @TeacherId, N'40', N'100',
             N'Demo-only subject for walkthroughs.', @TeacherId, GETDATE(), NULL, NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Subject WHERE SubjectCode = N'JXN-DEMO-ENG')
    BEGIN
        INSERT dbo.Subject
            (SubjectName, SubjectCode, AuthorName, SubjectTypeId, ClassId, TeacherId,
             PassMark, FullMark, Note, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (N'Demo English', N'JXN-DEMO-ENG', N'Junction LMS Demo',
             @SubjectTypeId, @ClassId, @TeacherId, N'40', N'100',
             N'Demo-only subject for walkthroughs.', @TeacherId, GETDATE(), NULL, NULL);
    END;

    SELECT @MathSubjectId = Id FROM dbo.Subject WHERE SubjectCode = N'JXN-DEMO-MATH';
    SELECT @EnglishSubjectId = Id FROM dbo.Subject WHERE SubjectCode = N'JXN-DEMO-ENG';

    IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentTitle = N'JXN-DEMO: Fractions practice')
    BEGIN
        INSERT dbo.Assignment
            (AssignmentTitle, ClassId, SubjectId, Deadline, AssignmentFile, Note,
             RunningYearId, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (N'JXN-DEMO: Fractions practice', @ClassId, @MathSubjectId,
             DATEADD(day, 14, CONVERT(date, GETDATE())), NULL,
             N'Demo assignment: solve the sample fractions worksheet.',
             @SessionYearId, @TeacherId, GETDATE(), NULL, NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentTitle = N'JXN-DEMO: Reading comprehension')
    BEGIN
        INSERT dbo.Assignment
            (AssignmentTitle, ClassId, SubjectId, Deadline, AssignmentFile, Note,
             RunningYearId, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (N'JXN-DEMO: Reading comprehension', @ClassId, @EnglishSubjectId,
             DATEADD(day, 18, CONVERT(date, GETDATE())), NULL,
             N'Demo assignment: read a short passage and answer five questions.',
             @SessionYearId, @TeacherId, GETDATE(), NULL, NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.ExamTerm WHERE ExamTitle = N'JXN-DEMO: Mid-term assessment')
    BEGIN
        INSERT dbo.ExamTerm
            (ExamTitle, StartDate, Note, AddedBy, DateAdded, ModifiedBy, DateModified, RunningYearId)
        VALUES
            (N'JXN-DEMO: Mid-term assessment', DATEADD(day, 21, CONVERT(date, GETDATE())),
             N'Demo exam term for walkthroughs.', @TeacherId, GETDATE(), NULL, NULL, @SessionYearId);
    END;

    SELECT @ExamTermId = Id FROM dbo.ExamTerm WHERE ExamTitle = N'JXN-DEMO: Mid-term assessment';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.ExamSchedule
        WHERE ExamTermId = @ExamTermId AND SubjectId = @MathSubjectId AND ClassId = @ClassId
    )
    BEGIN
        INSERT dbo.ExamSchedule
            (ExamTermId, ClassId, SubjectId, ExamDate, StartTime, EndTime, RoomNumber,
             Note, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (@ExamTermId, @ClassId, @MathSubjectId,
             DATEADD(day, 21, CONVERT(date, GETDATE())),
             DATEADD(hour, 9, DATEADD(day, 21, CONVERT(datetime, CONVERT(date, GETDATE())))),
             DATEADD(hour, 10, DATEADD(day, 21, CONVERT(datetime, CONVERT(date, GETDATE())))),
             N'DEMO-01', N'Demo schedule entry.', @TeacherId, GETDATE(), NULL, NULL);
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.ExamMark
        WHERE StudentId = @StudentId AND ExamTermId = @ExamTermId
          AND SubjectId = @MathSubjectId AND ClassId = @ClassId AND SectionId = @SectionId
    )
    BEGIN
        INSERT dbo.ExamMark
            (StudentId, ExamTermId, ClassId, SubjectId, SectionId, Mark, MarkObtain,
             ExamGradeId, Remark, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (@StudentId, @ExamTermId, @ClassId, @MathSubjectId, @SectionId,
             100, 84, @ExamGradeId, N'Demo result', @TeacherId, GETDATE(), NULL, NULL);
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Invoice
        WHERE ToStudentId = @StudentId AND FeesHead = N'JXN-DEMO: Monthly tuition'
    )
    BEGIN
        INSERT dbo.Invoice
            (FromSchool, ToStudentId, Dated, PaymentMethodId, SubTotal, Discount,
             PaymentStatus, DueAmount, Total, FeesHead, AddedBy, DateAdded, ModifiedBy, DateModified)
        VALUES
            (N'Junction LMS Demo School', @StudentId, GETDATE(),
             (SELECT TOP (1) Id FROM dbo.PaymentMethod ORDER BY Id),
             3000, 0, N'Unpaid', 3000, 3000, N'JXN-DEMO: Monthly tuition',
             @TeacherId, GETDATE(), NULL, NULL);
    END;

    COMMIT TRANSACTION;
    PRINT 'Junction LMS demo records are ready.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
