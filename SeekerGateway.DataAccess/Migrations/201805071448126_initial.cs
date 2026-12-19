namespace SeekerGateway.DataAccess.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AppSetting",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SchoolName = c.String(nullable: false, maxLength: 100),
                        Address = c.String(nullable: false, maxLength: 200),
                        Phone = c.String(nullable: false, maxLength: 15),
                        Fax = c.String(maxLength: 20),
                        Email = c.String(nullable: false, maxLength: 50),
                        Currency = c.String(nullable: false, maxLength: 50),
                        CurrencySymbol = c.String(nullable: false, maxLength: 10),
                        LanguageId = c.Int(nullable: false),
                        Logo = c.String(maxLength: 100),
                        RunningYearId = c.Int(nullable: false),
                        Location = c.String(maxLength: 50),
                        Facebook = c.String(maxLength: 100),
                        Twitter = c.String(maxLength: 100),
                        Linkedin = c.String(maxLength: 100),
                        GooglePlus = c.String(maxLength: 100),
                        Youtube = c.String(maxLength: 100),
                        Instagram = c.String(maxLength: 100),
                        Pinterest = c.String(maxLength: 100),
                        Footer = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Language", t => t.LanguageId)
                .ForeignKey("dbo.SessionYear", t => t.RunningYearId)
                .Index(t => t.LanguageId)
                .Index(t => t.RunningYearId);
            
            CreateTable(
                "dbo.Language",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SessionYear",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Details = c.String(maxLength: 100),
                        IsRunning = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Assignment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssignmentTitle = c.String(nullable: false, maxLength: 100),
                        ClassId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        Deadline = c.DateTime(nullable: false),
                        AssignmentFile = c.String(maxLength: 100),
                        Note = c.String(maxLength: 500),
                        RunningYearId = c.Int(nullable: false),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.SessionYear", t => t.RunningYearId)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ClassId)
                .Index(t => t.RunningYearId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.Classes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClassName = c.String(nullable: false, maxLength: 100),
                        AliasName = c.String(maxLength: 100),
                        TeacherId = c.Int(nullable: false),
                        MonthlyTutionFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AdmissionFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExamFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CertificateFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Note = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.TeacherId)
                .Index(t => t.TeacherId);
            
            CreateTable(
                "dbo.ClassRoutine",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClassId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        TeacherId = c.Int(nullable: false),
                        DayId = c.Int(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        RoomNumber = c.String(nullable: false, maxLength: 50),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.MDay", t => t.DayId)
                .ForeignKey("dbo.Section", t => t.SectionId)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .ForeignKey("dbo.User", t => t.TeacherId)
                .Index(t => t.ClassId)
                .Index(t => t.DayId)
                .Index(t => t.SectionId)
                .Index(t => t.SubjectId)
                .Index(t => t.TeacherId);
            
            CreateTable(
                "dbo.MDay",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Section",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClassId = c.Int(nullable: false),
                        SectionName = c.String(nullable: false, maxLength: 50),
                        TeacherId = c.Int(nullable: false),
                        Note = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.TeacherId)
                .Index(t => t.ClassId)
                .Index(t => t.TeacherId);
            
            CreateTable(
                "dbo.ExamMark",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        ExamTermId = c.Int(nullable: false),
                        ClassId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        Mark = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MarkObtain = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExamGradeId = c.Int(nullable: false),
                        Remark = c.String(maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId)
                .ForeignKey("dbo.ExamGrade", t => t.ExamGradeId)
                .ForeignKey("dbo.ExamTerm", t => t.ExamTermId, cascadeDelete: true)
                .ForeignKey("dbo.Section", t => t.SectionId)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ClassId)
                .Index(t => t.ExamGradeId)
                .Index(t => t.ExamTermId)
                .Index(t => t.SectionId)
                .Index(t => t.StudentId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.ExamGrade",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GradeName = c.String(nullable: false, maxLength: 20),
                        GradePoint = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MarkFrom = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MarkTo = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Note = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ExamTerm",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ExamTitle = c.String(nullable: false, maxLength: 100),
                        StartDate = c.DateTime(nullable: false),
                        Note = c.String(maxLength: 200),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                        RunningYearId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SessionYear", t => t.RunningYearId)
                .Index(t => t.RunningYearId);
            
            CreateTable(
                "dbo.ExamAttendance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        ExamTermId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        IsPresent = c.Boolean(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ExamTerm", t => t.ExamTermId, cascadeDelete: true)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ExamTermId)
                .Index(t => t.StudentId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.Student",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        GuardianId = c.Int(nullable: false),
                        PhoneNumber = c.String(nullable: false, maxLength: 15),
                        DateOfBirth = c.DateTime(nullable: false),
                        Address1 = c.String(maxLength: 200),
                        Address2 = c.String(maxLength: 200),
                        Religion = c.String(maxLength: 100),
                        RoleId = c.Int(nullable: false),
                        Email = c.String(nullable: false, maxLength: 50),
                        Password = c.String(nullable: false, maxLength: 100),
                        ProfilePicture = c.String(maxLength: 100),
                        GenderId = c.Int(nullable: false),
                        BloodGroup = c.String(maxLength: 20),
                        ClassId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        RollNumber = c.String(nullable: false, maxLength: 100),
                        RegistrationNo = c.String(maxLength: 100),
                        Discount = c.Decimal(precision: 18, scale: 2),
                        About = c.String(maxLength: 500),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId)
                .ForeignKey("dbo.Gender", t => t.GenderId)
                .ForeignKey("dbo.Guardian", t => t.GuardianId)
                .ForeignKey("dbo.Role", t => t.RoleId)
                .ForeignKey("dbo.Section", t => t.SectionId)
                .Index(t => t.ClassId)
                .Index(t => t.GenderId)
                .Index(t => t.GuardianId)
                .Index(t => t.RoleId)
                .Index(t => t.SectionId);
            
            CreateTable(
                "dbo.Gender",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserName = c.String(nullable: false, maxLength: 100),
                        Password = c.String(nullable: false, maxLength: 100),
                        FullName = c.String(nullable: false, maxLength: 100),
                        DesignationId = c.Int(nullable: false),
                        Phone = c.String(nullable: false, maxLength: 15),
                        Address1 = c.String(maxLength: 500),
                        Address2 = c.String(maxLength: 500),
                        GenderId = c.Int(nullable: false),
                        BloodGroup = c.String(maxLength: 10),
                        Religion = c.String(maxLength: 100),
                        RoleId = c.Int(nullable: false),
                        Email = c.String(nullable: false, maxLength: 50),
                        DateOfBirth = c.DateTime(nullable: false),
                        DateOfJoining = c.DateTime(nullable: false),
                        ProfilePicture = c.String(maxLength: 100),
                        Resume = c.String(maxLength: 100),
                        SalaryGradeId = c.Int(nullable: false),
                        SalaryTypeId = c.Int(nullable: false),
                        Facebook = c.String(maxLength: 100),
                        Linkedin = c.String(maxLength: 100),
                        Twitter = c.String(maxLength: 100),
                        Pinterest = c.String(maxLength: 100),
                        Youtube = c.String(maxLength: 100),
                        Instagram = c.String(maxLength: 100),
                        GooglePlus = c.String(maxLength: 100),
                        AboutUs = c.String(maxLength: 500),
                        CanLogin = c.Boolean(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Designation", t => t.DesignationId)
                .ForeignKey("dbo.Gender", t => t.GenderId)
                .ForeignKey("dbo.Role", t => t.RoleId)
                .ForeignKey("dbo.SalaryGrade", t => t.SalaryGradeId)
                .ForeignKey("dbo.SalaryType", t => t.SalaryTypeId)
                .Index(t => t.DesignationId)
                .Index(t => t.GenderId)
                .Index(t => t.RoleId)
                .Index(t => t.SalaryGradeId)
                .Index(t => t.SalaryTypeId);
            
            CreateTable(
                "dbo.Designation",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.HostelMember",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HostelRoomId = c.Int(nullable: false),
                        UserId = c.Int(),
                        StudentId = c.Int(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HostelRoom", t => t.HostelRoomId, cascadeDelete: true)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.HostelRoomId)
                .Index(t => t.StudentId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.HostelRoom",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HostalId = c.Int(nullable: false),
                        RoomNo = c.String(nullable: false, maxLength: 100),
                        IsAC = c.Boolean(nullable: false),
                        TotalSeat = c.Int(nullable: false),
                        PricePerSeat = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Hostel", t => t.HostalId)
                .Index(t => t.HostalId);
            
            CreateTable(
                "dbo.Hostel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HostelName = c.String(nullable: false, maxLength: 100),
                        HostelTypeId = c.Int(nullable: false),
                        Address = c.String(nullable: false, maxLength: 200),
                        ContactNumber = c.String(maxLength: 15),
                        Note = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HostelType", t => t.HostelTypeId)
                .Index(t => t.HostelTypeId);
            
            CreateTable(
                "dbo.HostelType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.LibraryMember",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LibraryId = c.String(nullable: false, maxLength: 100),
                        UserId = c.Int(),
                        StudentId = c.Int(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.StudentId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.LibraryIssueAndReturn",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LibraryBookId = c.Int(nullable: false),
                        LibraryMemberId = c.Int(nullable: false),
                        IssueDate = c.DateTime(nullable: false),
                        DueDate = c.DateTime(nullable: false),
                        ReturnDate = c.DateTime(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LibraryBook", t => t.LibraryBookId)
                .ForeignKey("dbo.LibraryMember", t => t.LibraryMemberId)
                .Index(t => t.LibraryBookId)
                .Index(t => t.LibraryMemberId);
            
            CreateTable(
                "dbo.LibraryBook",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BookTitle = c.String(nullable: false, maxLength: 100),
                        BookId = c.String(nullable: false, maxLength: 100),
                        ISBNNo = c.String(maxLength: 100),
                        Edition = c.String(maxLength: 100),
                        Author = c.String(maxLength: 100),
                        Language = c.String(maxLength: 100),
                        Price = c.String(maxLength: 50),
                        Quantity = c.Int(nullable: false),
                        AlmiraNo = c.String(maxLength: 100),
                        CoverPicture = c.String(maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MenuPermission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MenuId = c.Int(),
                        RoleId = c.Int(nullable: false),
                        UserId = c.Int(),
                        SortOrder = c.Int(),
                        IsCreate = c.Boolean(nullable: false),
                        IsRead = c.Boolean(nullable: false),
                        IsUpdate = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Menu", t => t.MenuId)
                .ForeignKey("dbo.Role", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.MenuId)
                .Index(t => t.RoleId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Menu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MenuText = c.String(nullable: false, maxLength: 100),
                        MenuURL = c.String(nullable: false, maxLength: 400),
                        ParentId = c.Int(),
                        SortOrder = c.Int(),
                        MenuIcon = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Menu", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.Role",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RoleName = c.String(nullable: false, maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Event",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EventTitle = c.String(nullable: false, maxLength: 100),
                        EventForRoleId = c.Int(nullable: false),
                        EventPlace = c.String(nullable: false, maxLength: 100),
                        FromDate = c.DateTime(nullable: false),
                        ToDate = c.DateTime(nullable: false),
                        EventImage = c.String(maxLength: 100),
                        Details = c.String(nullable: false, maxLength: 1000),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Role", t => t.EventForRoleId)
                .Index(t => t.EventForRoleId);
            
            CreateTable(
                "dbo.Guardian",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        GuardianRelationId = c.Int(nullable: false),
                        PhoneNumber = c.String(nullable: false, maxLength: 15),
                        Profession = c.String(maxLength: 100),
                        Address1 = c.String(maxLength: 200),
                        Address2 = c.String(maxLength: 200),
                        Religion = c.String(maxLength: 100),
                        RoleId = c.Int(nullable: false),
                        Email = c.String(nullable: false, maxLength: 50),
                        Password = c.String(nullable: false, maxLength: 100),
                        ProfilePicture = c.String(maxLength: 100),
                        About = c.String(maxLength: 500),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.GuardianRelation", t => t.GuardianRelationId)
                .ForeignKey("dbo.Role", t => t.RoleId)
                .Index(t => t.GuardianRelationId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.GuardianRelation",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Notice",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        PublishDate = c.DateTime(nullable: false),
                        NoticeForRoleId = c.Int(nullable: false),
                        Details = c.String(nullable: false, maxLength: 1000),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Role", t => t.NoticeForRoleId)
                .Index(t => t.NoticeForRoleId);
            
            CreateTable(
                "dbo.RoleUser",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RoleId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Role", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.RoleId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.MyDocument",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(),
                        StudentId = c.Int(),
                        Title = c.String(maxLength: 100),
                        FileName = c.String(maxLength: 100),
                        FileExtension = c.String(maxLength: 10),
                        FileSize = c.Decimal(precision: 18, scale: 2),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.StudentId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.SalaryGrade",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        BasicSalary = c.Decimal(nullable: false, precision: 18, scale: 2),
                        HouseRent = c.Decimal(precision: 18, scale: 2),
                        TransportAllowance = c.Decimal(precision: 18, scale: 2),
                        MedicalAllowance = c.Decimal(precision: 18, scale: 2),
                        OverTimeHourlyRate = c.Decimal(precision: 18, scale: 2),
                        ProvidentFund = c.Decimal(precision: 18, scale: 2),
                        HourlyRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalAllowance = c.Decimal(precision: 18, scale: 2),
                        TotalDeduction = c.Decimal(precision: 18, scale: 2),
                        GrossSalary = c.Decimal(precision: 18, scale: 2),
                        NetSalary = c.Decimal(precision: 18, scale: 2),
                        ShortNote = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SalaryPayment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SalaryGradeId = c.Int(nullable: false),
                        BasicSalary = c.Decimal(nullable: false, precision: 18, scale: 2),
                        HouseRent = c.Decimal(precision: 18, scale: 2),
                        TransportAllowance = c.Decimal(precision: 18, scale: 2),
                        MedicalAllowance = c.Decimal(precision: 18, scale: 2),
                        OverTimeHourlyRate = c.Decimal(precision: 18, scale: 2),
                        ProvidentFund = c.Decimal(precision: 18, scale: 2),
                        HourlyRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalAllowance = c.Decimal(precision: 18, scale: 2),
                        TotalDeduction = c.Decimal(precision: 18, scale: 2),
                        GrossSalary = c.Decimal(precision: 18, scale: 2),
                        NetSalary = c.Decimal(precision: 18, scale: 2),
                        OverTimeTotalHour = c.Decimal(precision: 18, scale: 2),
                        Bonus = c.Decimal(precision: 18, scale: 2),
                        Penalty = c.Decimal(precision: 18, scale: 2),
                        WhichMonth = c.DateTime(nullable: false),
                        PaymentMethodId = c.Int(nullable: false),
                        ExpenseId = c.Int(nullable: false),
                        Note = c.String(maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LedgerHead", t => t.ExpenseId)
                .ForeignKey("dbo.PaymentMethod", t => t.PaymentMethodId)
                .ForeignKey("dbo.SalaryGrade", t => t.SalaryGradeId, cascadeDelete: true)
                .Index(t => t.ExpenseId)
                .Index(t => t.PaymentMethodId)
                .Index(t => t.SalaryGradeId);
            
            CreateTable(
                "dbo.LedgerHead",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Head = c.String(nullable: false, maxLength: 100),
                        Note = c.String(maxLength: 200),
                        ParentId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LedgerHead", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.Expense",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ExpenseHeadId = c.Int(nullable: false),
                        PaymentMethodId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Dated = c.DateTime(nullable: false),
                        RunningYearId = c.Int(nullable: false),
                        Note = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LedgerHead", t => t.ExpenseHeadId)
                .ForeignKey("dbo.PaymentMethod", t => t.PaymentMethodId)
                .Index(t => t.ExpenseHeadId)
                .Index(t => t.PaymentMethodId);
            
            CreateTable(
                "dbo.PaymentMethod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Income",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IncomeHeadId = c.Int(nullable: false),
                        PaymentMethodId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Dated = c.DateTime(nullable: false),
                        RunningYearId = c.Int(nullable: false),
                        Note = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LedgerHead", t => t.IncomeHeadId)
                .ForeignKey("dbo.PaymentMethod", t => t.PaymentMethodId)
                .ForeignKey("dbo.SessionYear", t => t.RunningYearId)
                .Index(t => t.IncomeHeadId)
                .Index(t => t.PaymentMethodId)
                .Index(t => t.RunningYearId);
            
            CreateTable(
                "dbo.Invoice",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FromSchool = c.String(nullable: false, maxLength: 500),
                        ToStudentId = c.Int(nullable: false),
                        Dated = c.DateTime(nullable: false),
                        PaymentMethodId = c.Int(),
                        SubTotal = c.Decimal(precision: 18, scale: 2),
                        Discount = c.Decimal(precision: 18, scale: 2),
                        PaymentStatus = c.String(maxLength: 100),
                        DueAmount = c.Decimal(precision: 18, scale: 2),
                        Total = c.Decimal(precision: 18, scale: 2),
                        FeesHead = c.String(maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PaymentMethod", t => t.PaymentMethodId)
                .ForeignKey("dbo.Student", t => t.ToStudentId)
                .Index(t => t.PaymentMethodId)
                .Index(t => t.ToStudentId);
            
            CreateTable(
                "dbo.SalaryType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Subject",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SubjectName = c.String(nullable: false, maxLength: 100),
                        SubjectCode = c.String(maxLength: 50),
                        AuthorName = c.String(maxLength: 100),
                        SubjectTypeId = c.Int(nullable: false),
                        ClassId = c.Int(nullable: false),
                        TeacherId = c.Int(nullable: false),
                        PassMark = c.String(maxLength: 50),
                        FullMark = c.String(maxLength: 50),
                        Note = c.String(maxLength: 200),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.SubjectType", t => t.SubjectTypeId)
                .ForeignKey("dbo.User", t => t.TeacherId)
                .Index(t => t.ClassId)
                .Index(t => t.SubjectTypeId)
                .Index(t => t.TeacherId);
            
            CreateTable(
                "dbo.ExamSchedule",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ExamTermId = c.Int(nullable: false),
                        ClassId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        ExamDate = c.DateTime(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        RoomNumber = c.String(nullable: false, maxLength: 100),
                        Note = c.String(maxLength: 200),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId)
                .ForeignKey("dbo.ExamTerm", t => t.ExamTermId, cascadeDelete: true)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ClassId)
                .Index(t => t.ExamTermId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.ExamSuggestion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SuggestionTitle = c.String(nullable: false, maxLength: 100),
                        ExamTermId = c.Int(nullable: false),
                        ClassId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        Suggestion = c.String(maxLength: 100),
                        Note = c.String(maxLength: 500),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId)
                .ForeignKey("dbo.ExamTerm", t => t.ExamTermId, cascadeDelete: true)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ClassId)
                .Index(t => t.ExamTermId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.SubjectType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Syllabus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        ClassId = c.Int(nullable: false),
                        SubjectId = c.Int(nullable: false),
                        SyllabusFile = c.String(maxLength: 100),
                        ExtraNote = c.String(maxLength: 500),
                        RunningYearId = c.Int(nullable: false),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.SessionYear", t => t.RunningYearId)
                .ForeignKey("dbo.Subject", t => t.SubjectId)
                .Index(t => t.ClassId)
                .Index(t => t.RunningYearId)
                .Index(t => t.SubjectId);
            
            CreateTable(
                "dbo.TransportMember",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TransportRouteId = c.Int(nullable: false),
                        UserId = c.Int(),
                        StudentId = c.Int(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .ForeignKey("dbo.TransportRoute", t => t.TransportRouteId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.StudentId)
                .Index(t => t.TransportRouteId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.TransportRoute",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TransportRouteTitle = c.String(nullable: false, maxLength: 100),
                        RouteStart = c.String(nullable: false, maxLength: 150),
                        RouteEnd = c.String(nullable: false, maxLength: 150),
                        RouteFare = c.Decimal(precision: 18, scale: 2),
                        AssignVehicle = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserAttendance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        IsPresent = c.Boolean(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Promotion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        RunningSessionId = c.Int(nullable: false),
                        PromoteToSessionId = c.Int(nullable: false),
                        CurrentClassId = c.Int(nullable: false),
                        PromoteToClassId = c.Int(nullable: false),
                        PromoteToSectionId = c.Int(nullable: false),
                        ExamMarkId = c.Int(nullable: false),
                        NextRollNumber = c.String(nullable: false, maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classes", t => t.CurrentClassId)
                .ForeignKey("dbo.Classes", t => t.PromoteToClassId)
                .ForeignKey("dbo.ExamMark", t => t.ExamMarkId)
                .ForeignKey("dbo.Section", t => t.PromoteToSectionId)
                .ForeignKey("dbo.SessionYear", t => t.PromoteToSessionId)
                .ForeignKey("dbo.SessionYear", t => t.RunningSessionId)
                .ForeignKey("dbo.Student", t => t.StudentId)
                .Index(t => t.CurrentClassId)
                .Index(t => t.PromoteToClassId)
                .Index(t => t.ExamMarkId)
                .Index(t => t.PromoteToSectionId)
                .Index(t => t.PromoteToSessionId)
                .Index(t => t.RunningSessionId)
                .Index(t => t.StudentId);
            
            CreateTable(
                "dbo.StudentAttendance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        IsPresent = c.Boolean(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Student", t => t.StudentId, cascadeDelete: true)
                .Index(t => t.StudentId);
            
            CreateTable(
                "dbo.CertificateType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CertificateName = c.String(nullable: false, maxLength: 100),
                        SchoolName = c.String(nullable: false, maxLength: 100),
                        CertificateText = c.String(nullable: false, maxLength: 500),
                        FooterLeftText = c.String(maxLength: 100),
                        FooterMiddleText = c.String(maxLength: 100),
                        FooterRightText = c.String(maxLength: 100),
                        Background = c.String(maxLength: 100),
                        DateCreated = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EmailAttachment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmailMessageId = c.Int(nullable: false),
                        FileUrl = c.String(maxLength: 300),
                        IsDeleted = c.Boolean(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EmailMessage", t => t.EmailMessageId, cascadeDelete: true)
                .Index(t => t.EmailMessageId);
            
            CreateTable(
                "dbo.EmailMessage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FromUserId = c.Int(nullable: false),
                        Subject = c.String(maxLength: 200),
                        MailText = c.String(),
                        DateSend = c.DateTime(),
                        IsForStudent = c.Boolean(),
                        IsApproved = c.Boolean(),
                        ApprovedBy = c.Int(),
                        ApprovedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EmailMember",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmailMessageId = c.Int(nullable: false),
                        ToUserId = c.Int(nullable: false),
                        IsRead = c.Boolean(),
                        DateUpdated = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EmailMessage", t => t.EmailMessageId)
                .Index(t => t.EmailMessageId);
            
            CreateTable(
                "dbo.FeesHead",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Note = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Holiday",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        FromDate = c.DateTime(nullable: false),
                        ToDate = c.DateTime(nullable: false),
                        Note = c.String(maxLength: 100),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.News",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        PublishDate = c.DateTime(nullable: false),
                        NewsImage = c.String(maxLength: 100),
                        NewsText = c.String(nullable: false, maxLength: 2000),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Notification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TableName = c.String(maxLength: 100),
                        TableId = c.Int(),
                        Details = c.String(nullable: false, maxLength: 200),
                        ProcessToUrl = c.String(maxLength: 200),
                        IsRead = c.Boolean(),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                        ToUserId = c.Int(),
                        ToRoleId = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Setting",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SettingKey = c.String(nullable: false, maxLength: 100),
                        SettingValue = c.String(nullable: false, maxLength: 500),
                        SettingGroup = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TransportVehicle",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        VehicleNumber = c.String(nullable: false, maxLength: 100),
                        VehicleModel = c.String(maxLength: 100),
                        Driver = c.String(maxLength: 100),
                        VehicleLicense = c.String(maxLength: 100),
                        VehicleContact = c.String(nullable: false, maxLength: 100),
                        Note = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Visitor",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Phone = c.String(nullable: false, maxLength: 15),
                        ComingFrom = c.String(nullable: false, maxLength: 150),
                        MeetTo = c.String(nullable: false, maxLength: 100),
                        ReasonToMeet = c.String(nullable: false, maxLength: 200),
                        Remarks = c.String(maxLength: 200),
                        OnDate = c.DateTime(nullable: false),
                        AddedBy = c.Int(),
                        DateAdded = c.DateTime(),
                        ModifiedBy = c.Int(),
                        DateModified = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EmailAttachment", "EmailMessageId", "dbo.EmailMessage");
            DropForeignKey("dbo.EmailMember", "EmailMessageId", "dbo.EmailMessage");
            DropForeignKey("dbo.AppSetting", "RunningYearId", "dbo.SessionYear");
            DropForeignKey("dbo.Assignment", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.Assignment", "RunningYearId", "dbo.SessionYear");
            DropForeignKey("dbo.Assignment", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.Classes", "TeacherId", "dbo.User");
            DropForeignKey("dbo.ClassRoutine", "TeacherId", "dbo.User");
            DropForeignKey("dbo.ClassRoutine", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.ClassRoutine", "SectionId", "dbo.Section");
            DropForeignKey("dbo.Section", "TeacherId", "dbo.User");
            DropForeignKey("dbo.ExamMark", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.ExamMark", "StudentId", "dbo.Student");
            DropForeignKey("dbo.ExamMark", "SectionId", "dbo.Section");
            DropForeignKey("dbo.ExamMark", "ExamTermId", "dbo.ExamTerm");
            DropForeignKey("dbo.ExamTerm", "RunningYearId", "dbo.SessionYear");
            DropForeignKey("dbo.ExamAttendance", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.ExamAttendance", "StudentId", "dbo.Student");
            DropForeignKey("dbo.StudentAttendance", "StudentId", "dbo.Student");
            DropForeignKey("dbo.Student", "SectionId", "dbo.Section");
            DropForeignKey("dbo.Student", "RoleId", "dbo.Role");
            DropForeignKey("dbo.Promotion", "StudentId", "dbo.Student");
            DropForeignKey("dbo.Promotion", "RunningSessionId", "dbo.SessionYear");
            DropForeignKey("dbo.Promotion", "PromoteToSessionId", "dbo.SessionYear");
            DropForeignKey("dbo.Promotion", "PromoteToSectionId", "dbo.Section");
            DropForeignKey("dbo.Promotion", "ExamMarkId", "dbo.ExamMark");
            DropForeignKey("dbo.Promotion", "PromoteToClassId", "dbo.Classes");
            DropForeignKey("dbo.Promotion", "CurrentClassId", "dbo.Classes");
            DropForeignKey("dbo.Student", "GuardianId", "dbo.Guardian");
            DropForeignKey("dbo.Student", "GenderId", "dbo.Gender");
            DropForeignKey("dbo.UserAttendance", "UserId", "dbo.User");
            DropForeignKey("dbo.TransportMember", "UserId", "dbo.User");
            DropForeignKey("dbo.TransportMember", "TransportRouteId", "dbo.TransportRoute");
            DropForeignKey("dbo.TransportMember", "StudentId", "dbo.Student");
            DropForeignKey("dbo.Subject", "TeacherId", "dbo.User");
            DropForeignKey("dbo.Syllabus", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.Syllabus", "RunningYearId", "dbo.SessionYear");
            DropForeignKey("dbo.Syllabus", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.Subject", "SubjectTypeId", "dbo.SubjectType");
            DropForeignKey("dbo.ExamSuggestion", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.ExamSuggestion", "ExamTermId", "dbo.ExamTerm");
            DropForeignKey("dbo.ExamSuggestion", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.ExamSchedule", "SubjectId", "dbo.Subject");
            DropForeignKey("dbo.ExamSchedule", "ExamTermId", "dbo.ExamTerm");
            DropForeignKey("dbo.ExamSchedule", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.Subject", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.User", "SalaryTypeId", "dbo.SalaryType");
            DropForeignKey("dbo.User", "SalaryGradeId", "dbo.SalaryGrade");
            DropForeignKey("dbo.SalaryPayment", "SalaryGradeId", "dbo.SalaryGrade");
            DropForeignKey("dbo.SalaryPayment", "PaymentMethodId", "dbo.PaymentMethod");
            DropForeignKey("dbo.SalaryPayment", "ExpenseId", "dbo.LedgerHead");
            DropForeignKey("dbo.LedgerHead", "ParentId", "dbo.LedgerHead");
            DropForeignKey("dbo.Expense", "PaymentMethodId", "dbo.PaymentMethod");
            DropForeignKey("dbo.Invoice", "ToStudentId", "dbo.Student");
            DropForeignKey("dbo.Invoice", "PaymentMethodId", "dbo.PaymentMethod");
            DropForeignKey("dbo.Income", "RunningYearId", "dbo.SessionYear");
            DropForeignKey("dbo.Income", "PaymentMethodId", "dbo.PaymentMethod");
            DropForeignKey("dbo.Income", "IncomeHeadId", "dbo.LedgerHead");
            DropForeignKey("dbo.Expense", "ExpenseHeadId", "dbo.LedgerHead");
            DropForeignKey("dbo.User", "RoleId", "dbo.Role");
            DropForeignKey("dbo.MyDocument", "UserId", "dbo.User");
            DropForeignKey("dbo.MyDocument", "StudentId", "dbo.Student");
            DropForeignKey("dbo.MenuPermission", "UserId", "dbo.User");
            DropForeignKey("dbo.MenuPermission", "RoleId", "dbo.Role");
            DropForeignKey("dbo.RoleUser", "UserId", "dbo.User");
            DropForeignKey("dbo.RoleUser", "RoleId", "dbo.Role");
            DropForeignKey("dbo.Notice", "NoticeForRoleId", "dbo.Role");
            DropForeignKey("dbo.Guardian", "RoleId", "dbo.Role");
            DropForeignKey("dbo.Guardian", "GuardianRelationId", "dbo.GuardianRelation");
            DropForeignKey("dbo.Event", "EventForRoleId", "dbo.Role");
            DropForeignKey("dbo.MenuPermission", "MenuId", "dbo.Menu");
            DropForeignKey("dbo.Menu", "ParentId", "dbo.Menu");
            DropForeignKey("dbo.LibraryMember", "UserId", "dbo.User");
            DropForeignKey("dbo.LibraryMember", "StudentId", "dbo.Student");
            DropForeignKey("dbo.LibraryIssueAndReturn", "LibraryMemberId", "dbo.LibraryMember");
            DropForeignKey("dbo.LibraryIssueAndReturn", "LibraryBookId", "dbo.LibraryBook");
            DropForeignKey("dbo.HostelMember", "UserId", "dbo.User");
            DropForeignKey("dbo.HostelMember", "StudentId", "dbo.Student");
            DropForeignKey("dbo.HostelMember", "HostelRoomId", "dbo.HostelRoom");
            DropForeignKey("dbo.HostelRoom", "HostalId", "dbo.Hostel");
            DropForeignKey("dbo.Hostel", "HostelTypeId", "dbo.HostelType");
            DropForeignKey("dbo.User", "GenderId", "dbo.Gender");
            DropForeignKey("dbo.User", "DesignationId", "dbo.Designation");
            DropForeignKey("dbo.Student", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.ExamAttendance", "ExamTermId", "dbo.ExamTerm");
            DropForeignKey("dbo.ExamMark", "ExamGradeId", "dbo.ExamGrade");
            DropForeignKey("dbo.ExamMark", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.Section", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.ClassRoutine", "DayId", "dbo.MDay");
            DropForeignKey("dbo.ClassRoutine", "ClassId", "dbo.Classes");
            DropForeignKey("dbo.AppSetting", "LanguageId", "dbo.Language");
            DropIndex("dbo.EmailAttachment", new[] { "EmailMessageId" });
            DropIndex("dbo.EmailMember", new[] { "EmailMessageId" });
            DropIndex("dbo.AppSetting", new[] { "RunningYearId" });
            DropIndex("dbo.Assignment", new[] { "SubjectId" });
            DropIndex("dbo.Assignment", new[] { "RunningYearId" });
            DropIndex("dbo.Assignment", new[] { "ClassId" });
            DropIndex("dbo.Classes", new[] { "TeacherId" });
            DropIndex("dbo.ClassRoutine", new[] { "TeacherId" });
            DropIndex("dbo.ClassRoutine", new[] { "SubjectId" });
            DropIndex("dbo.ClassRoutine", new[] { "SectionId" });
            DropIndex("dbo.Section", new[] { "TeacherId" });
            DropIndex("dbo.ExamMark", new[] { "SubjectId" });
            DropIndex("dbo.ExamMark", new[] { "StudentId" });
            DropIndex("dbo.ExamMark", new[] { "SectionId" });
            DropIndex("dbo.ExamMark", new[] { "ExamTermId" });
            DropIndex("dbo.ExamTerm", new[] { "RunningYearId" });
            DropIndex("dbo.ExamAttendance", new[] { "SubjectId" });
            DropIndex("dbo.ExamAttendance", new[] { "StudentId" });
            DropIndex("dbo.StudentAttendance", new[] { "StudentId" });
            DropIndex("dbo.Student", new[] { "SectionId" });
            DropIndex("dbo.Student", new[] { "RoleId" });
            DropIndex("dbo.Promotion", new[] { "StudentId" });
            DropIndex("dbo.Promotion", new[] { "RunningSessionId" });
            DropIndex("dbo.Promotion", new[] { "PromoteToSessionId" });
            DropIndex("dbo.Promotion", new[] { "PromoteToSectionId" });
            DropIndex("dbo.Promotion", new[] { "ExamMarkId" });
            DropIndex("dbo.Promotion", new[] { "PromoteToClassId" });
            DropIndex("dbo.Promotion", new[] { "CurrentClassId" });
            DropIndex("dbo.Student", new[] { "GuardianId" });
            DropIndex("dbo.Student", new[] { "GenderId" });
            DropIndex("dbo.UserAttendance", new[] { "UserId" });
            DropIndex("dbo.TransportMember", new[] { "UserId" });
            DropIndex("dbo.TransportMember", new[] { "TransportRouteId" });
            DropIndex("dbo.TransportMember", new[] { "StudentId" });
            DropIndex("dbo.Subject", new[] { "TeacherId" });
            DropIndex("dbo.Syllabus", new[] { "SubjectId" });
            DropIndex("dbo.Syllabus", new[] { "RunningYearId" });
            DropIndex("dbo.Syllabus", new[] { "ClassId" });
            DropIndex("dbo.Subject", new[] { "SubjectTypeId" });
            DropIndex("dbo.ExamSuggestion", new[] { "SubjectId" });
            DropIndex("dbo.ExamSuggestion", new[] { "ExamTermId" });
            DropIndex("dbo.ExamSuggestion", new[] { "ClassId" });
            DropIndex("dbo.ExamSchedule", new[] { "SubjectId" });
            DropIndex("dbo.ExamSchedule", new[] { "ExamTermId" });
            DropIndex("dbo.ExamSchedule", new[] { "ClassId" });
            DropIndex("dbo.Subject", new[] { "ClassId" });
            DropIndex("dbo.User", new[] { "SalaryTypeId" });
            DropIndex("dbo.User", new[] { "SalaryGradeId" });
            DropIndex("dbo.SalaryPayment", new[] { "SalaryGradeId" });
            DropIndex("dbo.SalaryPayment", new[] { "PaymentMethodId" });
            DropIndex("dbo.SalaryPayment", new[] { "ExpenseId" });
            DropIndex("dbo.LedgerHead", new[] { "ParentId" });
            DropIndex("dbo.Expense", new[] { "PaymentMethodId" });
            DropIndex("dbo.Invoice", new[] { "ToStudentId" });
            DropIndex("dbo.Invoice", new[] { "PaymentMethodId" });
            DropIndex("dbo.Income", new[] { "RunningYearId" });
            DropIndex("dbo.Income", new[] { "PaymentMethodId" });
            DropIndex("dbo.Income", new[] { "IncomeHeadId" });
            DropIndex("dbo.Expense", new[] { "ExpenseHeadId" });
            DropIndex("dbo.User", new[] { "RoleId" });
            DropIndex("dbo.MyDocument", new[] { "UserId" });
            DropIndex("dbo.MyDocument", new[] { "StudentId" });
            DropIndex("dbo.MenuPermission", new[] { "UserId" });
            DropIndex("dbo.MenuPermission", new[] { "RoleId" });
            DropIndex("dbo.RoleUser", new[] { "UserId" });
            DropIndex("dbo.RoleUser", new[] { "RoleId" });
            DropIndex("dbo.Notice", new[] { "NoticeForRoleId" });
            DropIndex("dbo.Guardian", new[] { "RoleId" });
            DropIndex("dbo.Guardian", new[] { "GuardianRelationId" });
            DropIndex("dbo.Event", new[] { "EventForRoleId" });
            DropIndex("dbo.MenuPermission", new[] { "MenuId" });
            DropIndex("dbo.Menu", new[] { "ParentId" });
            DropIndex("dbo.LibraryMember", new[] { "UserId" });
            DropIndex("dbo.LibraryMember", new[] { "StudentId" });
            DropIndex("dbo.LibraryIssueAndReturn", new[] { "LibraryMemberId" });
            DropIndex("dbo.LibraryIssueAndReturn", new[] { "LibraryBookId" });
            DropIndex("dbo.HostelMember", new[] { "UserId" });
            DropIndex("dbo.HostelMember", new[] { "StudentId" });
            DropIndex("dbo.HostelMember", new[] { "HostelRoomId" });
            DropIndex("dbo.HostelRoom", new[] { "HostalId" });
            DropIndex("dbo.Hostel", new[] { "HostelTypeId" });
            DropIndex("dbo.User", new[] { "GenderId" });
            DropIndex("dbo.User", new[] { "DesignationId" });
            DropIndex("dbo.Student", new[] { "ClassId" });
            DropIndex("dbo.ExamAttendance", new[] { "ExamTermId" });
            DropIndex("dbo.ExamMark", new[] { "ExamGradeId" });
            DropIndex("dbo.ExamMark", new[] { "ClassId" });
            DropIndex("dbo.Section", new[] { "ClassId" });
            DropIndex("dbo.ClassRoutine", new[] { "DayId" });
            DropIndex("dbo.ClassRoutine", new[] { "ClassId" });
            DropIndex("dbo.AppSetting", new[] { "LanguageId" });
            DropTable("dbo.Visitor");
            DropTable("dbo.TransportVehicle");
            DropTable("dbo.Setting");
            DropTable("dbo.Notification");
            DropTable("dbo.News");
            DropTable("dbo.Holiday");
            DropTable("dbo.FeesHead");
            DropTable("dbo.EmailMember");
            DropTable("dbo.EmailMessage");
            DropTable("dbo.EmailAttachment");
            DropTable("dbo.CertificateType");
            DropTable("dbo.StudentAttendance");
            DropTable("dbo.Promotion");
            DropTable("dbo.UserAttendance");
            DropTable("dbo.TransportRoute");
            DropTable("dbo.TransportMember");
            DropTable("dbo.Syllabus");
            DropTable("dbo.SubjectType");
            DropTable("dbo.ExamSuggestion");
            DropTable("dbo.ExamSchedule");
            DropTable("dbo.Subject");
            DropTable("dbo.SalaryType");
            DropTable("dbo.Invoice");
            DropTable("dbo.Income");
            DropTable("dbo.PaymentMethod");
            DropTable("dbo.Expense");
            DropTable("dbo.LedgerHead");
            DropTable("dbo.SalaryPayment");
            DropTable("dbo.SalaryGrade");
            DropTable("dbo.MyDocument");
            DropTable("dbo.RoleUser");
            DropTable("dbo.Notice");
            DropTable("dbo.GuardianRelation");
            DropTable("dbo.Guardian");
            DropTable("dbo.Event");
            DropTable("dbo.Role");
            DropTable("dbo.Menu");
            DropTable("dbo.MenuPermission");
            DropTable("dbo.LibraryBook");
            DropTable("dbo.LibraryIssueAndReturn");
            DropTable("dbo.LibraryMember");
            DropTable("dbo.HostelType");
            DropTable("dbo.Hostel");
            DropTable("dbo.HostelRoom");
            DropTable("dbo.HostelMember");
            DropTable("dbo.Designation");
            DropTable("dbo.User");
            DropTable("dbo.Gender");
            DropTable("dbo.Student");
            DropTable("dbo.ExamAttendance");
            DropTable("dbo.ExamTerm");
            DropTable("dbo.ExamGrade");
            DropTable("dbo.ExamMark");
            DropTable("dbo.Section");
            DropTable("dbo.MDay");
            DropTable("dbo.ClassRoutine");
            DropTable("dbo.Classes");
            DropTable("dbo.Assignment");
            DropTable("dbo.SessionYear");
            DropTable("dbo.Language");
            DropTable("dbo.AppSetting");
        }
    }
}
