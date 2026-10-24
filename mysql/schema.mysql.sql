-- Junction LMS: MySQL schema conversion draft
-- Generated from the legacy SQL Server db script.sql.
-- Review and test against a disposable MySQL 8 database before use.
-- Data INSERTs, SQL Server migration history, foreign keys, and app provider configuration are not migrated by this schema-only file.
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- Source table: LibraryBook
CREATE TABLE `LibraryBook` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `BookTitle` `nvarchar`(100) NOT NULL, `BookId` `nvarchar`(100) NOT NULL, `ISBNNo` `nvarchar`(100) NULL, `Edition` `nvarchar`(100) NULL, `Author` `nvarchar`(100) NULL, `Language` `nvarchar`(100) NULL, `Price` `nvarchar`(50) NULL, `Quantity` `INT` NOT NULL, `AlmiraNo` `nvarchar`(100) NULL, `CoverPicture` `nvarchar`(100) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LedgerHead
CREATE TABLE `LedgerHead` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Head` `nvarchar`(100) NOT NULL, `Note` `nvarchar`(200) NULL, `ParentId` `INT` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Language
CREATE TABLE `Language` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelType
CREATE TABLE `HostelType` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Role
CREATE TABLE `Role` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `RoleName` `nvarchar`(50) NOT NULL, `IsActive` `TINYINT(1)` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Menu
CREATE TABLE `Menu` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `MenuText` `nvarchar`(100) NOT NULL, `MenuURL` `nvarchar`(400) NOT NULL, `ParentId` `INT` NULL, `SortOrder` `INT` NULL, `MenuIcon` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MDay
CREATE TABLE `MDay` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(20) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: PaymentMethod
CREATE TABLE `PaymentMethod` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Notification
CREATE TABLE `Notification` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `TableName` `nvarchar`(100) NULL, `TableId` `INT` NULL, `Details` `nvarchar`(200) NOT NULL, `ProcessToUrl` `nvarchar`(200) NULL, `IsRead` `TINYINT(1)` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, `ToUserId` `INT` NULL, `ToRoleId` `INT` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: CertificateType
CREATE TABLE `CertificateType` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `CertificateName` `nvarchar`(100) NOT NULL, `SchoolName` `nvarchar`(100) NOT NULL, `CertificateText` `nvarchar`(500) NOT NULL, `FooterLeftText` `nvarchar`(100) NULL, `FooterMiddleText` `nvarchar`(100) NULL, `FooterRightText` `nvarchar`(100) NULL, `Background` `nvarchar`(100) NULL, `DATECreated` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: __MigrationHistory
CREATE TABLE `__MigrationHistory` ( `MigrationId` `nvarchar`(150) NOT NULL, `ContextKey` `nvarchar`(300) NOT NULL, `Model` `varbinary`(max) NOT NULL, `ProductVersion` `nvarchar`(32) NOT NULL, PRIMARY KEY ( `MigrationId`, `ContextKey` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailMessage
CREATE TABLE `EmailMessage` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `FromUserId` `INT` NOT NULL, `Subject` `nvarchar`(200) NULL, `MailText` `nvarchar`(max) NULL, `DATESend` `DATETIME` NULL, `IsForStudent` `TINYINT(1)` NULL, `IsApproved` `TINYINT(1)` NULL, `ApprovedBy` `INT` NULL, `ApprovedDATE` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Gender
CREATE TABLE `Gender` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(50) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: FeesHead
CREATE TABLE `FeesHead` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, `Amount` `decimal`(18, 2) NOT NULL, `Note` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamGrade
CREATE TABLE `ExamGrade` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `GradeName` `nvarchar`(20) NOT NULL, `GradePoINT` `decimal`(18, 2) NOT NULL, `MarkFrom` `decimal`(18, 2) NOT NULL, `MarkTo` `decimal`(18, 2) NOT NULL, `Note` `nvarchar`(200) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Designation
CREATE TABLE `Designation` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Holiday
CREATE TABLE `Holiday` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Title` `nvarchar`(100) NOT NULL, `FromDATE` `DATETIME` NOT NULL, `ToDATE` `DATETIME` NOT NULL, `Note` `nvarchar`(100) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: GuardianRelation
CREATE TABLE `GuardianRelation` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(50) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportVehicle
CREATE TABLE `TransportVehicle` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `VehicleNumber` `nvarchar`(100) NOT NULL, `VehicleModel` `nvarchar`(100) NULL, `Driver` `nvarchar`(100) NULL, `VehicleLicense` `nvarchar`(100) NULL, `VehicleContact` `nvarchar`(100) NOT NULL, `Note` `nvarchar`(200) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportRoute
CREATE TABLE `TransportRoute` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `TransportRouteTitle` `nvarchar`(100) NOT NULL, `RouteStart` `nvarchar`(150) NOT NULL, `RouteEnd` `nvarchar`(150) NOT NULL, `RouteFare` `decimal`(18, 2) NULL, `AssignVehicle` `nvarchar`(500) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Visitor
CREATE TABLE `Visitor` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, `Phone` `nvarchar`(15) NOT NULL, `ComingFrom` `nvarchar`(150) NOT NULL, `MeetTo` `nvarchar`(100) NOT NULL, `ReasonToMeet` `nvarchar`(200) NOT NULL, `Remarks` `nvarchar`(200) NULL, `OnDATE` `DATETIME` NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SubjectType
CREATE TABLE `SubjectType` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Setting
CREATE TABLE `Setting` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `SettingKey` `nvarchar`(100) NOT NULL, `SettingValue` `nvarchar`(500) NOT NULL, `SettingGroup` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SessionYear
CREATE TABLE `SessionYear` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(50) NOT NULL, `Details` `nvarchar`(100) NULL, `IsRunning` `TINYINT(1)` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryGrade
CREATE TABLE `SalaryGrade` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, `BasicSalary` `decimal`(18, 2) NOT NULL, `HouseRent` `decimal`(18, 2) NULL, `TransportAllowance` `decimal`(18, 2) NULL, `MedicalAllowance` `decimal`(18, 2) NULL, `OverTimeHourlyRate` `decimal`(18, 2) NULL, `ProvidentFund` `decimal`(18, 2) NULL, `HourlyRate` `decimal`(18, 2) NOT NULL, `TotalAllowance` `decimal`(18, 2) NULL, `TotalDeduction` `decimal`(18, 2) NULL, `GrossSalary` `decimal`(18, 2) NULL, `NetSalary` `decimal`(18, 2) NULL, `ShortNote` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: News
CREATE TABLE `News` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Title` `nvarchar`(100) NOT NULL, `PublishDATE` `DATETIME` NOT NULL, `NewsImage` `nvarchar`(100) NULL, `NewsText` `nvarchar`(2000) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryType
CREATE TABLE `SalaryType` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Name` `nvarchar`(100) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: SalaryPayment
CREATE TABLE `SalaryPayment` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `SalaryGradeId` `INT` NOT NULL, `BasicSalary` `decimal`(18, 2) NOT NULL, `HouseRent` `decimal`(18, 2) NULL, `TransportAllowance` `decimal`(18, 2) NULL, `MedicalAllowance` `decimal`(18, 2) NULL, `OverTimeHourlyRate` `decimal`(18, 2) NULL, `ProvidentFund` `decimal`(18, 2) NULL, `HourlyRate` `decimal`(18, 2) NOT NULL, `TotalAllowance` `decimal`(18, 2) NULL, `TotalDeduction` `decimal`(18, 2) NULL, `GrossSalary` `decimal`(18, 2) NULL, `NetSalary` `decimal`(18, 2) NULL, `OverTimeTotalHour` `decimal`(18, 2) NULL, `Bonus` `decimal`(18, 2) NULL, `Penalty` `decimal`(18, 2) NULL, `WhichMonth` `DATETIME` NOT NULL, `PaymentMethodId` `INT` NOT NULL, `ExpenseId` `INT` NOT NULL, `Note` `nvarchar`(100) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: User
CREATE TABLE `User` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `UserName` `nvarchar`(100) NOT NULL, `Password` `nvarchar`(100) NOT NULL, `FullName` `nvarchar`(100) NOT NULL, `DesignationId` `INT` NOT NULL, `Phone` `nvarchar`(15) NOT NULL, `Address1` `nvarchar`(500) NULL, `Address2` `nvarchar`(500) NULL, `GenderId` `INT` NOT NULL, `BloodGroup` `nvarchar`(10) NULL, `Religion` `nvarchar`(100) NULL, `RoleId` `INT` NOT NULL, `Email` `nvarchar`(50) NOT NULL, `DATEOfBirth` `DATETIME` NOT NULL, `DATEOfJoining` `DATETIME` NOT NULL, `ProfilePicture` `nvarchar`(100) NULL, `Resume` `nvarchar`(100) NULL, `SalaryGradeId` `INT` NOT NULL, `SalaryTypeId` `INT` NOT NULL, `Facebook` `nvarchar`(100) NULL, `Linkedin` `nvarchar`(100) NULL, `Twitter` `nvarchar`(100) NULL, `PINTerest` `nvarchar`(100) NULL, `Youtube` `nvarchar`(100) NULL, `Instagram` `nvarchar`(100) NULL, `GooglePlus` `nvarchar`(100) NULL, `AboutUs` `nvarchar`(500) NULL, `CanLogin` `TINYINT(1)` NOT NULL, `IsActive` `TINYINT(1)` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Guardian
CREATE TABLE `Guardian` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `FullName` `nvarchar`(100) NOT NULL, `GuardianRelationId` `INT` NOT NULL, `PhoneNumber` `nvarchar`(15) NOT NULL, `Profession` `nvarchar`(100) NULL, `Address1` `nvarchar`(200) NULL, `Address2` `nvarchar`(200) NULL, `Religion` `nvarchar`(100) NULL, `RoleId` `INT` NOT NULL, `Email` `nvarchar`(50) NOT NULL, `Password` `nvarchar`(100) NOT NULL, `ProfilePicture` `nvarchar`(100) NULL, `About` `nvarchar`(500) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Expense
CREATE TABLE `Expense` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ExpenseHeadId` `INT` NOT NULL, `PaymentMethodId` `INT` NOT NULL, `Amount` `decimal`(18, 2) NOT NULL, `DATEd` `DATETIME` NOT NULL, `RunningYearId` `INT` NOT NULL, `Note` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamTerm
CREATE TABLE `ExamTerm` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ExamTitle` `nvarchar`(100) NOT NULL, `StartDATE` `DATETIME` NOT NULL, `Note` `nvarchar`(200) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, `RunningYearId` `INT` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailMember
CREATE TABLE `EmailMember` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `EmailMessageId` `INT` NOT NULL, `ToUserId` `INT` NOT NULL, `IsRead` `TINYINT(1)` NULL, `DATEUpDATEd` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: EmailAttachment
CREATE TABLE `EmailAttachment` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `EmailMessageId` `INT` NOT NULL, `FileUrl` `nvarchar`(300) NULL, `IsDeleted` `TINYINT(1)` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: AppSetting
CREATE TABLE `AppSetting` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `SchoolName` `nvarchar`(100) NOT NULL, `Address` `nvarchar`(200) NOT NULL, `Phone` `nvarchar`(15) NOT NULL, `Fax` `nvarchar`(20) NULL, `Email` `nvarchar`(50) NOT NULL, `Currency` `nvarchar`(50) NOT NULL, `CurrencySymbol` `nvarchar`(10) NOT NULL, `LanguageId` `INT` NOT NULL, `Logo` `nvarchar`(100) NULL, `RunningYearId` `INT` NOT NULL, `Location` `nvarchar`(50) NULL, `Facebook` `nvarchar`(100) NULL, `Twitter` `nvarchar`(100) NULL, `Linkedin` `nvarchar`(100) NULL, `GooglePlus` `nvarchar`(100) NULL, `Youtube` `nvarchar`(100) NULL, `Instagram` `nvarchar`(100) NULL, `PINTerest` `nvarchar`(100) NULL, `Footer` `nvarchar`(500) NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Notice
CREATE TABLE `Notice` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Title` `nvarchar`(100) NOT NULL, `PublishDATE` `DATETIME` NOT NULL, `NoticeForRoleId` `INT` NOT NULL, `Details` `nvarchar`(1000) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Income
CREATE TABLE `Income` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `IncomeHeadId` `INT` NOT NULL, `PaymentMethodId` `INT` NOT NULL, `Amount` `decimal`(18, 2) NOT NULL, `DATEd` `DATETIME` NOT NULL, `RunningYearId` `INT` NOT NULL, `Note` `nvarchar`(100) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Event
CREATE TABLE `Event` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `EventTitle` `nvarchar`(100) NOT NULL, `EventForRoleId` `INT` NOT NULL, `EventPlace` `nvarchar`(100) NOT NULL, `FromDATE` `DATETIME` NOT NULL, `ToDATE` `DATETIME` NOT NULL, `EventImage` `nvarchar`(100) NULL, `Details` `nvarchar`(1000) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Hostel
CREATE TABLE `Hostel` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `HostelName` `nvarchar`(100) NOT NULL, `HostelTypeId` `INT` NOT NULL, `Address` `nvarchar`(200) NOT NULL, `ContactNumber` `nvarchar`(15) NULL, `Note` `nvarchar`(200) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelRoom
CREATE TABLE `HostelRoom` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `HostalId` `INT` NOT NULL, `RoomNo` `nvarchar`(100) NOT NULL, `IsAC` `TINYINT(1)` NOT NULL, `TotalSeat` `INT` NOT NULL, `PricePerSeat` `decimal`(18, 2) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Classes
CREATE TABLE `Classes` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ClassName` `nvarchar`(100) NOT NULL, `AliasName` `nvarchar`(100) NULL, `TeacherId` `INT` NOT NULL, `MonthlyTutionFee` `decimal`(18, 2) NOT NULL, `AdmissionFee` `decimal`(18, 2) NOT NULL, `ExamFee` `decimal`(18, 2) NOT NULL, `CertificateFee` `decimal`(18, 2) NOT NULL, `Note` `nvarchar`(500) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: UserAttendance
CREATE TABLE `UserAttendance` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `UserId` `INT` NOT NULL, `IsPresent` `TINYINT(1)` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MenuPermission
CREATE TABLE `MenuPermission` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `MenuId` `INT` NULL, `RoleId` `INT` NOT NULL, `UserId` `INT` NULL, `SortOrder` `INT` NULL, `IsCreate` `TINYINT(1)` NOT NULL, `IsRead` `TINYINT(1)` NOT NULL, `IsUpDATE` `TINYINT(1)` NOT NULL, `IsDelete` `TINYINT(1)` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: RoleUser
CREATE TABLE `RoleUser` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `RoleId` `INT` NOT NULL, `UserId` `INT` NOT NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Section
CREATE TABLE `Section` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ClassId` `INT` NOT NULL, `SectionName` `nvarchar`(50) NOT NULL, `TeacherId` `INT` NOT NULL, `Note` `nvarchar`(500) NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Subject
CREATE TABLE `Subject` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `SubjectName` `nvarchar`(100) NOT NULL, `SubjectCode` `nvarchar`(50) NULL, `AuthorName` `nvarchar`(100) NULL, `SubjectTypeId` `INT` NOT NULL, `ClassId` `INT` NOT NULL, `TeacherId` `INT` NOT NULL, `PassMark` `nvarchar`(50) NULL, `FullMark` `nvarchar`(50) NULL, `Note` `nvarchar`(200) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Assignment
CREATE TABLE `Assignment` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `AssignmentTitle` `nvarchar`(100) NOT NULL, `ClassId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `Deadline` `DATETIME` NOT NULL, `AssignmentFile` `nvarchar`(100) NULL, `Note` `nvarchar`(500) NULL, `RunningYearId` `INT` NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamSuggestion
CREATE TABLE `ExamSuggestion` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `SuggestionTitle` `nvarchar`(100) NOT NULL, `ExamTermId` `INT` NOT NULL, `ClassId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `Suggestion` `nvarchar`(100) NULL, `Note` `nvarchar`(500) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamSchedule
CREATE TABLE `ExamSchedule` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ExamTermId` `INT` NOT NULL, `ClassId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `ExamDATE` `DATETIME` NOT NULL, `StartTime` `DATETIME` NOT NULL, `EndTime` `DATETIME` NOT NULL, `RoomNumber` `nvarchar`(100) NOT NULL, `Note` `nvarchar`(200) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ClassRoutine
CREATE TABLE `ClassRoutine` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `ClassId` `INT` NOT NULL, `SectionId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `TeacherId` `INT` NOT NULL, `DayId` `INT` NOT NULL, `StartTime` `DATETIME` NOT NULL, `EndTime` `DATETIME` NOT NULL, `RoomNumber` `nvarchar`(50) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Student
CREATE TABLE `Student` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `FullName` `nvarchar`(100) NOT NULL, `GuardianId` `INT` NOT NULL, `PhoneNumber` `nvarchar`(15) NOT NULL, `DATEOfBirth` `DATETIME` NOT NULL, `Address1` `nvarchar`(200) NULL, `Address2` `nvarchar`(200) NULL, `Religion` `nvarchar`(100) NULL, `RoleId` `INT` NOT NULL, `Email` `nvarchar`(50) NOT NULL, `Password` `nvarchar`(100) NOT NULL, `ProfilePicture` `nvarchar`(100) NULL, `GenderId` `INT` NOT NULL, `BloodGroup` `nvarchar`(20) NULL, `ClassId` `INT` NOT NULL, `SectionId` `INT` NOT NULL, `RollNumber` `nvarchar`(100) NOT NULL, `RegistrationNo` `nvarchar`(100) NULL, `Discount` `decimal`(18, 2) NULL, `About` `nvarchar`(500) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Syllabus
CREATE TABLE `Syllabus` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `Title` `nvarchar`(100) NOT NULL, `ClassId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `SyllabusFile` `nvarchar`(100) NULL, `ExtraNote` `nvarchar`(500) NULL, `RunningYearId` `INT` NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: TransportMember
CREATE TABLE `TransportMember` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `TransportRouteId` `INT` NOT NULL, `UserId` `INT` NULL, `StudentId` `INT` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: StudentAttendance
CREATE TABLE `StudentAttendance` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `StudentId` `INT` NOT NULL, `IsPresent` `TINYINT(1)` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: MyDocument
CREATE TABLE `MyDocument` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `UserId` `INT` NULL, `StudentId` `INT` NULL, `Title` `nvarchar`(100) NULL, `FileName` `nvarchar`(100) NULL, `FileExtension` `nvarchar`(10) NULL, `FileSize` `decimal`(18, 2) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamAttendance
CREATE TABLE `ExamAttendance` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `StudentId` `INT` NOT NULL, `ExamTermId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `IsPresent` `TINYINT(1)` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: ExamMark
CREATE TABLE `ExamMark` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `StudentId` `INT` NOT NULL, `ExamTermId` `INT` NOT NULL, `ClassId` `INT` NOT NULL, `SubjectId` `INT` NOT NULL, `SectionId` `INT` NOT NULL, `Mark` `decimal`(18, 2) NOT NULL, `MarkObtain` `decimal`(18, 2) NOT NULL, `ExamGradeId` `INT` NOT NULL, `Remark` `nvarchar`(100) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Invoice
CREATE TABLE `Invoice` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `FromSchool` `nvarchar`(500) NOT NULL, `ToStudentId` `INT` NOT NULL, `DATEd` `DATETIME` NOT NULL, `PaymentMethodId` `INT` NULL, `SubTotal` `decimal`(18, 2) NULL, `Discount` `decimal`(18, 2) NULL, `PaymentStatus` `nvarchar`(100) NULL, `DueAmount` `decimal`(18, 2) NULL, `Total` `decimal`(18, 2) NULL, `FeesHead` `nvarchar`(100) NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: HostelMember
CREATE TABLE `HostelMember` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `HostelRoomId` `INT` NOT NULL, `UserId` `INT` NULL, `StudentId` `INT` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LibraryMember
CREATE TABLE `LibraryMember` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `LibraryId` `nvarchar`(100) NOT NULL, `UserId` `INT` NULL, `StudentId` `INT` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: Promotion
CREATE TABLE `Promotion` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `StudentId` `INT` NOT NULL, `RunningSessionId` `INT` NOT NULL, `PromoteToSessionId` `INT` NOT NULL, `CurrentClassId` `INT` NOT NULL, `PromoteToClassId` `INT` NOT NULL, `PromoteToSectionId` `INT` NOT NULL, `ExamMarkId` `INT` NOT NULL, `NextRollNumber` `nvarchar`(100) NOT NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Source table: LibraryIssueAndReturn
CREATE TABLE `LibraryIssueAndReturn` ( `Id` `INT` NOT NULL AUTO_INCREMENT, `LibraryBookId` `INT` NOT NULL, `LibraryMemberId` `INT` NOT NULL, `IssueDATE` `DATETIME` NOT NULL, `DueDATE` `DATETIME` NOT NULL, `ReturnDATE` `DATETIME` NULL, `AddedBy` `INT` NULL, `DATEAdded` `DATETIME` NULL, `ModifiedBy` `INT` NULL, `DATEModified` `DATETIME` NULL, PRIMARY KEY ( `Id` )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;
