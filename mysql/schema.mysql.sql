-- Junction LMS: MySQL schema conversion draft
-- Converted from the legacy SQL Server schema in db script.sql.
-- SCHEMA ONLY: source INSERT data and SQL Server-specific migration metadata are not converted.
-- Review and test in a disposable MySQL 8 database; do not use directly in production.
SET NAMES utf8mb4;

-- Source table: LibraryBook
CREATE TABLE `LibraryBook` (`Id` INT NOT NULL AUTO_INCREMENT, `BookTitle` VARCHAR(100) NOT NULL, `BookId` VARCHAR(100) NOT NULL, `ISBNNo` VARCHAR(100) NULL, `Edition` VARCHAR(100) NULL, `Author` VARCHAR(100) NULL, `Language` VARCHAR(100) NULL, `Price` VARCHAR(50) NULL, `Quantity` INT NOT NULL, `AlmiraNo` VARCHAR(100) NULL, `CoverPicture` VARCHAR(100) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LedgerHead
CREATE TABLE `LedgerHead` (`Id` INT NOT NULL AUTO_INCREMENT, `Head` VARCHAR(100) NOT NULL, `Note` VARCHAR(200) NULL, `ParentId` INT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Language
CREATE TABLE `Language` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelType
CREATE TABLE `HostelType` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Role
CREATE TABLE `Role` (`Id` INT NOT NULL AUTO_INCREMENT, `RoleName` VARCHAR(50) NOT NULL, `IsActive` TINYINT(1) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Menu
CREATE TABLE `Menu` (`Id` INT NOT NULL AUTO_INCREMENT, `MenuText` VARCHAR(100) NOT NULL, `MenuURL` VARCHAR(400) NOT NULL, `ParentId` INT NULL, `SortOrder` INT NULL, `MenuIcon` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MDay
CREATE TABLE `MDay` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(20) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: PaymentMethod
CREATE TABLE `PaymentMethod` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Notification
CREATE TABLE `Notification` (`Id` INT NOT NULL AUTO_INCREMENT, `TableName` VARCHAR(100) NULL, `TableId` INT NULL, `Details` VARCHAR(200) NOT NULL, `ProcessToUrl` VARCHAR(200) NULL, `IsRead` TINYINT(1) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, `ToUserId` INT NULL, `ToRoleId` INT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: CertificateType
CREATE TABLE `CertificateType` (`Id` INT NOT NULL AUTO_INCREMENT, `CertificateName` VARCHAR(100) NOT NULL, `SchoolName` VARCHAR(100) NOT NULL, `CertificateText` VARCHAR(500) NOT NULL, `FooterLeftText` VARCHAR(100) NULL, `FooterMiddleText` VARCHAR(100) NULL, `FooterRightText` VARCHAR(100) NULL, `Background` VARCHAR(100) NULL, `DateCreated` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: __MigrationHistory
CREATE TABLE `__MigrationHistory` (`MigrationId` VARCHAR(150) NOT NULL, `ContextKey` VARCHAR(300) NOT NULL, `Model` `varbinary`(max) NOT NULL, `ProductVersion` VARCHAR(32) NOT NULL, PRIMARY KEY ( `MigrationId` ASC, `ContextKey` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailMessage
CREATE TABLE `EmailMessage` (`Id` INT NOT NULL AUTO_INCREMENT, `FromUserId` INT NOT NULL, `Subject` VARCHAR(200) NULL, `MailText` LONGTEXT NULL, `DateSend` DATETIME NULL, `IsForStudent` TINYINT(1) NULL, `IsApproved` TINYINT(1) NULL, `ApprovedBy` INT NULL, `ApprovedDate` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Gender
CREATE TABLE `Gender` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(50) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: FeesHead
CREATE TABLE `FeesHead` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, `Amount` DECIMAL(18,2) NOT NULL, `Note` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamGrade
CREATE TABLE `ExamGrade` (`Id` INT NOT NULL AUTO_INCREMENT, `GradeName` VARCHAR(20) NOT NULL, `GradePoint` DECIMAL(18,2) NOT NULL, `MarkFrom` DECIMAL(18,2) NOT NULL, `MarkTo` DECIMAL(18,2) NOT NULL, `Note` VARCHAR(200) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Designation
CREATE TABLE `Designation` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Holiday
CREATE TABLE `Holiday` (`Id` INT NOT NULL AUTO_INCREMENT, `Title` VARCHAR(100) NOT NULL, `FromDate` DATETIME NOT NULL, `ToDate` DATETIME NOT NULL, `Note` VARCHAR(100) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: GuardianRelation
CREATE TABLE `GuardianRelation` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(50) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportVehicle
CREATE TABLE `TransportVehicle` (`Id` INT NOT NULL AUTO_INCREMENT, `VehicleNumber` VARCHAR(100) NOT NULL, `VehicleModel` VARCHAR(100) NULL, `Driver` VARCHAR(100) NULL, `VehicleLicense` VARCHAR(100) NULL, `VehicleContact` VARCHAR(100) NOT NULL, `Note` VARCHAR(200) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportRoute
CREATE TABLE `TransportRoute` (`Id` INT NOT NULL AUTO_INCREMENT, `TransportRouteTitle` VARCHAR(100) NOT NULL, `RouteStart` VARCHAR(150) NOT NULL, `RouteEnd` VARCHAR(150) NOT NULL, `RouteFare` DECIMAL(18,2) NULL, `AssignVehicle` VARCHAR(500) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Visitor
CREATE TABLE `Visitor` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, `Phone` VARCHAR(15) NOT NULL, `ComingFrom` VARCHAR(150) NOT NULL, `MeetTo` VARCHAR(100) NOT NULL, `ReasonToMeet` VARCHAR(200) NOT NULL, `Remarks` VARCHAR(200) NULL, `OnDate` DATETIME NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SubjectType
CREATE TABLE `SubjectType` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Setting
CREATE TABLE `Setting` (`Id` INT NOT NULL AUTO_INCREMENT, `SettingKey` VARCHAR(100) NOT NULL, `SettingValue` VARCHAR(500) NOT NULL, `SettingGroup` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SessionYear
CREATE TABLE `SessionYear` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(50) NOT NULL, `Details` VARCHAR(100) NULL, `IsRunning` TINYINT(1) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryGrade
CREATE TABLE `SalaryGrade` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, `BasicSalary` DECIMAL(18,2) NOT NULL, `HouseRent` DECIMAL(18,2) NULL, `TransportAllowance` DECIMAL(18,2) NULL, `MedicalAllowance` DECIMAL(18,2) NULL, `OverTimeHourlyRate` DECIMAL(18,2) NULL, `ProvidentFund` DECIMAL(18,2) NULL, `HourlyRate` DECIMAL(18,2) NOT NULL, `TotalAllowance` DECIMAL(18,2) NULL, `TotalDeduction` DECIMAL(18,2) NULL, `GrossSalary` DECIMAL(18,2) NULL, `NetSalary` DECIMAL(18,2) NULL, `ShortNote` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: News
CREATE TABLE `News` (`Id` INT NOT NULL AUTO_INCREMENT, `Title` VARCHAR(100) NOT NULL, `PublishDate` DATETIME NOT NULL, `NewsImage` VARCHAR(100) NULL, `NewsText` VARCHAR(2000) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryType
CREATE TABLE `SalaryType` (`Id` INT NOT NULL AUTO_INCREMENT, `Name` VARCHAR(100) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryPayment
CREATE TABLE `SalaryPayment` (`Id` INT NOT NULL AUTO_INCREMENT, `SalaryGradeId` INT NOT NULL, `BasicSalary` DECIMAL(18,2) NOT NULL, `HouseRent` DECIMAL(18,2) NULL, `TransportAllowance` DECIMAL(18,2) NULL, `MedicalAllowance` DECIMAL(18,2) NULL, `OverTimeHourlyRate` DECIMAL(18,2) NULL, `ProvidentFund` DECIMAL(18,2) NULL, `HourlyRate` DECIMAL(18,2) NOT NULL, `TotalAllowance` DECIMAL(18,2) NULL, `TotalDeduction` DECIMAL(18,2) NULL, `GrossSalary` DECIMAL(18,2) NULL, `NetSalary` DECIMAL(18,2) NULL, `OverTimeTotalHour` DECIMAL(18,2) NULL, `Bonus` DECIMAL(18,2) NULL, `Penalty` DECIMAL(18,2) NULL, `WhichMonth` DATETIME NOT NULL, `PaymentMethodId` INT NOT NULL, `ExpenseId` INT NOT NULL, `Note` VARCHAR(100) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: User
CREATE TABLE `User` (`Id` INT NOT NULL AUTO_INCREMENT, `UserName` VARCHAR(100) NOT NULL, `Password` VARCHAR(100) NOT NULL, `FullName` VARCHAR(100) NOT NULL, `DesignationId` INT NOT NULL, `Phone` VARCHAR(15) NOT NULL, `Address1` VARCHAR(500) NULL, `Address2` VARCHAR(500) NULL, `GenderId` INT NOT NULL, `BloodGroup` VARCHAR(10) NULL, `Religion` VARCHAR(100) NULL, `RoleId` INT NOT NULL, `Email` VARCHAR(50) NOT NULL, `DateOfBirth` DATETIME NOT NULL, `DateOfJoining` DATETIME NOT NULL, `ProfilePicture` VARCHAR(100) NULL, `Resume` VARCHAR(100) NULL, `SalaryGradeId` INT NOT NULL, `SalaryTypeId` INT NOT NULL, `Facebook` VARCHAR(100) NULL, `Linkedin` VARCHAR(100) NULL, `Twitter` VARCHAR(100) NULL, `Pinterest` VARCHAR(100) NULL, `Youtube` VARCHAR(100) NULL, `Instagram` VARCHAR(100) NULL, `GooglePlus` VARCHAR(100) NULL, `AboutUs` VARCHAR(500) NULL, `CanLogin` TINYINT(1) NOT NULL, `IsActive` TINYINT(1) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Guardian
CREATE TABLE `Guardian` (`Id` INT NOT NULL AUTO_INCREMENT, `FullName` VARCHAR(100) NOT NULL, `GuardianRelationId` INT NOT NULL, `PhoneNumber` VARCHAR(15) NOT NULL, `Profession` VARCHAR(100) NULL, `Address1` VARCHAR(200) NULL, `Address2` VARCHAR(200) NULL, `Religion` VARCHAR(100) NULL, `RoleId` INT NOT NULL, `Email` VARCHAR(50) NOT NULL, `Password` VARCHAR(100) NOT NULL, `ProfilePicture` VARCHAR(100) NULL, `About` VARCHAR(500) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Expense
CREATE TABLE `Expense` (`Id` INT NOT NULL AUTO_INCREMENT, `ExpenseHeadId` INT NOT NULL, `PaymentMethodId` INT NOT NULL, `Amount` DECIMAL(18,2) NOT NULL, `Dated` DATETIME NOT NULL, `RunningYearId` INT NOT NULL, `Note` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamTerm
CREATE TABLE `ExamTerm` (`Id` INT NOT NULL AUTO_INCREMENT, `ExamTitle` VARCHAR(100) NOT NULL, `StartDate` DATETIME NOT NULL, `Note` VARCHAR(200) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, `RunningYearId` INT NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailMember
CREATE TABLE `EmailMember` (`Id` INT NOT NULL AUTO_INCREMENT, `EmailMessageId` INT NOT NULL, `ToUserId` INT NOT NULL, `IsRead` TINYINT(1) NULL, `DateUpdated` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailAttachment
CREATE TABLE `EmailAttachment` (`Id` INT NOT NULL AUTO_INCREMENT, `EmailMessageId` INT NOT NULL, `FileUrl` VARCHAR(300) NULL, `IsDeleted` TINYINT(1) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: AppSetting
CREATE TABLE `AppSetting` (`Id` INT NOT NULL AUTO_INCREMENT, `SchoolName` VARCHAR(100) NOT NULL, `Address` VARCHAR(200) NOT NULL, `Phone` VARCHAR(15) NOT NULL, `Fax` VARCHAR(20) NULL, `Email` VARCHAR(50) NOT NULL, `Currency` VARCHAR(50) NOT NULL, `CurrencySymbol` VARCHAR(10) NOT NULL, `LanguageId` INT NOT NULL, `Logo` VARCHAR(100) NULL, `RunningYearId` INT NOT NULL, `Location` VARCHAR(50) NULL, `Facebook` VARCHAR(100) NULL, `Twitter` VARCHAR(100) NULL, `Linkedin` VARCHAR(100) NULL, `GooglePlus` VARCHAR(100) NULL, `Youtube` VARCHAR(100) NULL, `Instagram` VARCHAR(100) NULL, `Pinterest` VARCHAR(100) NULL, `Footer` VARCHAR(500) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Notice
CREATE TABLE `Notice` (`Id` INT NOT NULL AUTO_INCREMENT, `Title` VARCHAR(100) NOT NULL, `PublishDate` DATETIME NOT NULL, `NoticeForRoleId` INT NOT NULL, `Details` VARCHAR(1000) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Income
CREATE TABLE `Income` (`Id` INT NOT NULL AUTO_INCREMENT, `IncomeHeadId` INT NOT NULL, `PaymentMethodId` INT NOT NULL, `Amount` DECIMAL(18,2) NOT NULL, `Dated` DATETIME NOT NULL, `RunningYearId` INT NOT NULL, `Note` VARCHAR(100) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Event
CREATE TABLE `Event` (`Id` INT NOT NULL AUTO_INCREMENT, `EventTitle` VARCHAR(100) NOT NULL, `EventForRoleId` INT NOT NULL, `EventPlace` VARCHAR(100) NOT NULL, `FromDate` DATETIME NOT NULL, `ToDate` DATETIME NOT NULL, `EventImage` VARCHAR(100) NULL, `Details` VARCHAR(1000) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Hostel
CREATE TABLE `Hostel` (`Id` INT NOT NULL AUTO_INCREMENT, `HostelName` VARCHAR(100) NOT NULL, `HostelTypeId` INT NOT NULL, `Address` VARCHAR(200) NOT NULL, `ContactNumber` VARCHAR(15) NULL, `Note` VARCHAR(200) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelRoom
CREATE TABLE `HostelRoom` (`Id` INT NOT NULL AUTO_INCREMENT, `HostalId` INT NOT NULL, `RoomNo` VARCHAR(100) NOT NULL, `IsAC` TINYINT(1) NOT NULL, `TotalSeat` INT NOT NULL, `PricePerSeat` DECIMAL(18,2) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Classes
CREATE TABLE `Classes` (`Id` INT NOT NULL AUTO_INCREMENT, `ClassName` VARCHAR(100) NOT NULL, `AliasName` VARCHAR(100) NULL, `TeacherId` INT NOT NULL, `MonthlyTutionFee` DECIMAL(18,2) NOT NULL, `AdmissionFee` DECIMAL(18,2) NOT NULL, `ExamFee` DECIMAL(18,2) NOT NULL, `CertificateFee` DECIMAL(18,2) NOT NULL, `Note` VARCHAR(500) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: UserAttendance
CREATE TABLE `UserAttendance` (`Id` INT NOT NULL AUTO_INCREMENT, `UserId` INT NOT NULL, `IsPresent` TINYINT(1) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MenuPermission
CREATE TABLE `MenuPermission` (`Id` INT NOT NULL AUTO_INCREMENT, `MenuId` INT NULL, `RoleId` INT NOT NULL, `UserId` INT NULL, `SortOrder` INT NULL, `IsCreate` TINYINT(1) NOT NULL, `IsRead` TINYINT(1) NOT NULL, `IsUpdate` TINYINT(1) NOT NULL, `IsDelete` TINYINT(1) NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: RoleUser
CREATE TABLE `RoleUser` (`Id` INT NOT NULL AUTO_INCREMENT, `RoleId` INT NOT NULL, `UserId` INT NOT NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Section
CREATE TABLE `Section` (`Id` INT NOT NULL AUTO_INCREMENT, `ClassId` INT NOT NULL, `SectionName` VARCHAR(50) NOT NULL, `TeacherId` INT NOT NULL, `Note` VARCHAR(500) NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Subject
CREATE TABLE `Subject` (`Id` INT NOT NULL AUTO_INCREMENT, `SubjectName` VARCHAR(100) NOT NULL, `SubjectCode` VARCHAR(50) NULL, `AuthorName` VARCHAR(100) NULL, `SubjectTypeId` INT NOT NULL, `ClassId` INT NOT NULL, `TeacherId` INT NOT NULL, `PassMark` VARCHAR(50) NULL, `FullMark` VARCHAR(50) NULL, `Note` VARCHAR(200) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Assignment
CREATE TABLE `Assignment` (`Id` INT NOT NULL AUTO_INCREMENT, `AssignmentTitle` VARCHAR(100) NOT NULL, `ClassId` INT NOT NULL, `SubjectId` INT NOT NULL, `Deadline` DATETIME NOT NULL, `AssignmentFile` VARCHAR(100) NULL, `Note` VARCHAR(500) NULL, `RunningYearId` INT NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamSuggestion
CREATE TABLE `ExamSuggestion` (`Id` INT NOT NULL AUTO_INCREMENT, `SuggestionTitle` VARCHAR(100) NOT NULL, `ExamTermId` INT NOT NULL, `ClassId` INT NOT NULL, `SubjectId` INT NOT NULL, `Suggestion` VARCHAR(100) NULL, `Note` VARCHAR(500) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamSchedule
CREATE TABLE `ExamSchedule` (`Id` INT NOT NULL AUTO_INCREMENT, `ExamTermId` INT NOT NULL, `ClassId` INT NOT NULL, `SubjectId` INT NOT NULL, `ExamDate` DATETIME NOT NULL, `StartTime` DATETIME NOT NULL, `EndTime` DATETIME NOT NULL, `RoomNumber` VARCHAR(100) NOT NULL, `Note` VARCHAR(200) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ClassRoutine
CREATE TABLE `ClassRoutine` (`Id` INT NOT NULL AUTO_INCREMENT, `ClassId` INT NOT NULL, `SectionId` INT NOT NULL, `SubjectId` INT NOT NULL, `TeacherId` INT NOT NULL, `DayId` INT NOT NULL, `StartTime` DATETIME NOT NULL, `EndTime` DATETIME NOT NULL, `RoomNumber` VARCHAR(50) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Student
CREATE TABLE `Student` (`Id` INT NOT NULL AUTO_INCREMENT, `FullName` VARCHAR(100) NOT NULL, `GuardianId` INT NOT NULL, `PhoneNumber` VARCHAR(15) NOT NULL, `DateOfBirth` DATETIME NOT NULL, `Address1` VARCHAR(200) NULL, `Address2` VARCHAR(200) NULL, `Religion` VARCHAR(100) NULL, `RoleId` INT NOT NULL, `Email` VARCHAR(50) NOT NULL, `Password` VARCHAR(100) NOT NULL, `ProfilePicture` VARCHAR(100) NULL, `GenderId` INT NOT NULL, `BloodGroup` VARCHAR(20) NULL, `ClassId` INT NOT NULL, `SectionId` INT NOT NULL, `RollNumber` VARCHAR(100) NOT NULL, `RegistrationNo` VARCHAR(100) NULL, `Discount` DECIMAL(18,2) NULL, `About` VARCHAR(500) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Syllabus
CREATE TABLE `Syllabus` (`Id` INT NOT NULL AUTO_INCREMENT, `Title` VARCHAR(100) NOT NULL, `ClassId` INT NOT NULL, `SubjectId` INT NOT NULL, `SyllabusFile` VARCHAR(100) NULL, `ExtraNote` VARCHAR(500) NULL, `RunningYearId` INT NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportMember
CREATE TABLE `TransportMember` (`Id` INT NOT NULL AUTO_INCREMENT, `TransportRouteId` INT NOT NULL, `UserId` INT NULL, `StudentId` INT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: StudentAttendance
CREATE TABLE `StudentAttendance` (`Id` INT NOT NULL AUTO_INCREMENT, `StudentId` INT NOT NULL, `IsPresent` TINYINT(1) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MyDocument
CREATE TABLE `MyDocument` (`Id` INT NOT NULL AUTO_INCREMENT, `UserId` INT NULL, `StudentId` INT NULL, `Title` VARCHAR(100) NULL, `FileName` VARCHAR(100) NULL, `FileExtension` VARCHAR(10) NULL, `FileSize` DECIMAL(18,2) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamAttendance
CREATE TABLE `ExamAttendance` (`Id` INT NOT NULL AUTO_INCREMENT, `StudentId` INT NOT NULL, `ExamTermId` INT NOT NULL, `SubjectId` INT NOT NULL, `IsPresent` TINYINT(1) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamMark
CREATE TABLE `ExamMark` (`Id` INT NOT NULL AUTO_INCREMENT, `StudentId` INT NOT NULL, `ExamTermId` INT NOT NULL, `ClassId` INT NOT NULL, `SubjectId` INT NOT NULL, `SectionId` INT NOT NULL, `Mark` DECIMAL(18,2) NOT NULL, `MarkObtain` DECIMAL(18,2) NOT NULL, `ExamGradeId` INT NOT NULL, `Remark` VARCHAR(100) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Invoice
CREATE TABLE `Invoice` (`Id` INT NOT NULL AUTO_INCREMENT, `FromSchool` VARCHAR(500) NOT NULL, `ToStudentId` INT NOT NULL, `Dated` DATETIME NOT NULL, `PaymentMethodId` INT NULL, `SubTotal` DECIMAL(18,2) NULL, `Discount` DECIMAL(18,2) NULL, `PaymentStatus` VARCHAR(100) NULL, `DueAmount` DECIMAL(18,2) NULL, `Total` DECIMAL(18,2) NULL, `FeesHead` VARCHAR(100) NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelMember
CREATE TABLE `HostelMember` (`Id` INT NOT NULL AUTO_INCREMENT, `HostelRoomId` INT NOT NULL, `UserId` INT NULL, `StudentId` INT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LibraryMember
CREATE TABLE `LibraryMember` (`Id` INT NOT NULL AUTO_INCREMENT, `LibraryId` VARCHAR(100) NOT NULL, `UserId` INT NULL, `StudentId` INT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Promotion
CREATE TABLE `Promotion` (`Id` INT NOT NULL AUTO_INCREMENT, `StudentId` INT NOT NULL, `RunningSessionId` INT NOT NULL, `PromoteToSessionId` INT NOT NULL, `CurrentClassId` INT NOT NULL, `PromoteToClassId` INT NOT NULL, `PromoteToSectionId` INT NOT NULL, `ExamMarkId` INT NOT NULL, `NextRollNumber` VARCHAR(100) NOT NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LibraryIssueAndReturn
CREATE TABLE `LibraryIssueAndReturn` (`Id` INT NOT NULL AUTO_INCREMENT, `LibraryBookId` INT NOT NULL, `LibraryMemberId` INT NOT NULL, `IssueDate` DATETIME NOT NULL, `DueDate` DATETIME NOT NULL, `ReturnDate` DATETIME NULL, `AddedBy` INT NULL, `DateAdded` DATETIME NULL, `ModifiedBy` INT NULL, `DateModified` DATETIME NULL, PRIMARY KEY ( `Id` ASC )) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
