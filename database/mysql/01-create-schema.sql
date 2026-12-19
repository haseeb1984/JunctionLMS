-- GENERATED FROM THE LEGACY SQL SERVER DUMP; REVIEW BEFORE USE.
-- Schema only: intentionally excludes INSERT data and SQL Server __MigrationHistory.
-- Run database/mysql/00-create-database.sql first, then run this file against a fresh local database.
-- Source inventory: 61 application tables, 544 columns, 61 primary keys, 91 foreign keys.
USE `dbseekergatewayschool`;
SET NAMES utf8mb4;

CREATE TABLE `LibraryBook` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `BookTitle` VARCHAR(100) NOT NULL,
  `BookId` VARCHAR(100) NOT NULL,
  `ISBNNo` VARCHAR(100) NULL,
  `Edition` VARCHAR(100) NULL,
  `Author` VARCHAR(100) NULL,
  `Language` VARCHAR(100) NULL,
  `Price` VARCHAR(50) NULL,
  `Quantity` INT NOT NULL,
  `AlmiraNo` VARCHAR(100) NULL,
  `CoverPicture` VARCHAR(100) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LedgerHead` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Head` VARCHAR(100) NOT NULL,
  `Note` VARCHAR(200) NULL,
  `ParentId` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Language` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `HostelType` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Role` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `RoleName` VARCHAR(50) NOT NULL,
  `IsActive` TINYINT(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Menu` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `MenuText` VARCHAR(100) NOT NULL,
  `MenuURL` VARCHAR(400) NOT NULL,
  `ParentId` INT NULL,
  `SortOrder` INT NULL,
  `MenuIcon` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MDay` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(20) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PaymentMethod` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Notification` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TableName` VARCHAR(100) NULL,
  `TableId` INT NULL,
  `Details` VARCHAR(200) NOT NULL,
  `ProcessToUrl` VARCHAR(200) NULL,
  `IsRead` TINYINT(1) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  `ToUserId` INT NULL,
  `ToRoleId` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CertificateType` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CertificateName` VARCHAR(100) NOT NULL,
  `SchoolName` VARCHAR(100) NOT NULL,
  `CertificateText` VARCHAR(500) NOT NULL,
  `FooterLeftText` VARCHAR(100) NULL,
  `FooterMiddleText` VARCHAR(100) NULL,
  `FooterRightText` VARCHAR(100) NULL,
  `Background` VARCHAR(100) NULL,
  `DateCreated` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmailMessage` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FromUserId` INT NOT NULL,
  `Subject` VARCHAR(200) NULL,
  `MailText` LONGTEXT NULL,
  `DateSend` DATETIME NULL,
  `IsForStudent` TINYINT(1) NULL,
  `IsApproved` TINYINT(1) NULL,
  `ApprovedBy` INT NULL,
  `ApprovedDate` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Gender` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FeesHead` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  `Amount` DECIMAL(18,2) NOT NULL,
  `Note` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamGrade` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GradeName` VARCHAR(20) NOT NULL,
  `GradePoint` DECIMAL(18,2) NOT NULL,
  `MarkFrom` DECIMAL(18,2) NOT NULL,
  `MarkTo` DECIMAL(18,2) NOT NULL,
  `Note` VARCHAR(200) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Designation` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Holiday` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(100) NOT NULL,
  `FromDate` DATETIME NOT NULL,
  `ToDate` DATETIME NOT NULL,
  `Note` VARCHAR(100) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GuardianRelation` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TransportVehicle` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `VehicleNumber` VARCHAR(100) NOT NULL,
  `VehicleModel` VARCHAR(100) NULL,
  `Driver` VARCHAR(100) NULL,
  `VehicleLicense` VARCHAR(100) NULL,
  `VehicleContact` VARCHAR(100) NOT NULL,
  `Note` VARCHAR(200) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TransportRoute` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TransportRouteTitle` VARCHAR(100) NOT NULL,
  `RouteStart` VARCHAR(150) NOT NULL,
  `RouteEnd` VARCHAR(150) NOT NULL,
  `RouteFare` DECIMAL(18,2) NULL,
  `AssignVehicle` VARCHAR(500) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Visitor` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  `Phone` VARCHAR(15) NOT NULL,
  `ComingFrom` VARCHAR(150) NOT NULL,
  `MeetTo` VARCHAR(100) NOT NULL,
  `ReasonToMeet` VARCHAR(200) NOT NULL,
  `Remarks` VARCHAR(200) NULL,
  `OnDate` DATETIME NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SubjectType` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Setting` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SettingKey` VARCHAR(100) NOT NULL,
  `SettingValue` VARCHAR(500) NOT NULL,
  `SettingGroup` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SessionYear` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(50) NOT NULL,
  `Details` VARCHAR(100) NULL,
  `IsRunning` TINYINT(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SalaryGrade` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  `BasicSalary` DECIMAL(18,2) NOT NULL,
  `HouseRent` DECIMAL(18,2) NULL,
  `TransportAllowance` DECIMAL(18,2) NULL,
  `MedicalAllowance` DECIMAL(18,2) NULL,
  `OverTimeHourlyRate` DECIMAL(18,2) NULL,
  `ProvidentFund` DECIMAL(18,2) NULL,
  `HourlyRate` DECIMAL(18,2) NOT NULL,
  `TotalAllowance` DECIMAL(18,2) NULL,
  `TotalDeduction` DECIMAL(18,2) NULL,
  `GrossSalary` DECIMAL(18,2) NULL,
  `NetSalary` DECIMAL(18,2) NULL,
  `ShortNote` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `News` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(100) NOT NULL,
  `PublishDate` DATETIME NOT NULL,
  `NewsImage` VARCHAR(100) NULL,
  `NewsText` VARCHAR(2000) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SalaryType` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SalaryPayment` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SalaryGradeId` INT NOT NULL,
  `BasicSalary` DECIMAL(18,2) NOT NULL,
  `HouseRent` DECIMAL(18,2) NULL,
  `TransportAllowance` DECIMAL(18,2) NULL,
  `MedicalAllowance` DECIMAL(18,2) NULL,
  `OverTimeHourlyRate` DECIMAL(18,2) NULL,
  `ProvidentFund` DECIMAL(18,2) NULL,
  `HourlyRate` DECIMAL(18,2) NOT NULL,
  `TotalAllowance` DECIMAL(18,2) NULL,
  `TotalDeduction` DECIMAL(18,2) NULL,
  `GrossSalary` DECIMAL(18,2) NULL,
  `NetSalary` DECIMAL(18,2) NULL,
  `OverTimeTotalHour` DECIMAL(18,2) NULL,
  `Bonus` DECIMAL(18,2) NULL,
  `Penalty` DECIMAL(18,2) NULL,
  `WhichMonth` DATETIME NOT NULL,
  `PaymentMethodId` INT NOT NULL,
  `ExpenseId` INT NOT NULL,
  `Note` VARCHAR(100) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `User` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(100) NOT NULL,
  `Password` VARCHAR(100) NOT NULL,
  `FullName` VARCHAR(100) NOT NULL,
  `DesignationId` INT NOT NULL,
  `Phone` VARCHAR(15) NOT NULL,
  `Address1` VARCHAR(500) NULL,
  `Address2` VARCHAR(500) NULL,
  `GenderId` INT NOT NULL,
  `BloodGroup` VARCHAR(10) NULL,
  `Religion` VARCHAR(100) NULL,
  `RoleId` INT NOT NULL,
  `Email` VARCHAR(50) NOT NULL,
  `DateOfBirth` DATETIME NOT NULL,
  `DateOfJoining` DATETIME NOT NULL,
  `ProfilePicture` VARCHAR(100) NULL,
  `Resume` VARCHAR(100) NULL,
  `SalaryGradeId` INT NOT NULL,
  `SalaryTypeId` INT NOT NULL,
  `Facebook` VARCHAR(100) NULL,
  `Linkedin` VARCHAR(100) NULL,
  `Twitter` VARCHAR(100) NULL,
  `Pinterest` VARCHAR(100) NULL,
  `Youtube` VARCHAR(100) NULL,
  `Instagram` VARCHAR(100) NULL,
  `GooglePlus` VARCHAR(100) NULL,
  `AboutUs` VARCHAR(500) NULL,
  `CanLogin` TINYINT(1) NOT NULL,
  `IsActive` TINYINT(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Guardian` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FullName` VARCHAR(100) NOT NULL,
  `GuardianRelationId` INT NOT NULL,
  `PhoneNumber` VARCHAR(15) NOT NULL,
  `Profession` VARCHAR(100) NULL,
  `Address1` VARCHAR(200) NULL,
  `Address2` VARCHAR(200) NULL,
  `Religion` VARCHAR(100) NULL,
  `RoleId` INT NOT NULL,
  `Email` VARCHAR(50) NOT NULL,
  `Password` VARCHAR(100) NOT NULL,
  `ProfilePicture` VARCHAR(100) NULL,
  `About` VARCHAR(500) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Expense` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExpenseHeadId` INT NOT NULL,
  `PaymentMethodId` INT NOT NULL,
  `Amount` DECIMAL(18,2) NOT NULL,
  `Dated` DATETIME NOT NULL,
  `RunningYearId` INT NOT NULL,
  `Note` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamTerm` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExamTitle` VARCHAR(100) NOT NULL,
  `StartDate` DATETIME NOT NULL,
  `Note` VARCHAR(200) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  `RunningYearId` INT NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmailMember` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmailMessageId` INT NOT NULL,
  `ToUserId` INT NOT NULL,
  `IsRead` TINYINT(1) NULL,
  `DateUpdated` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmailAttachment` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmailMessageId` INT NOT NULL,
  `FileUrl` VARCHAR(300) NULL,
  `IsDeleted` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AppSetting` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SchoolName` VARCHAR(100) NOT NULL,
  `Address` VARCHAR(200) NOT NULL,
  `Phone` VARCHAR(15) NOT NULL,
  `Fax` VARCHAR(20) NULL,
  `Email` VARCHAR(50) NOT NULL,
  `Currency` VARCHAR(50) NOT NULL,
  `CurrencySymbol` VARCHAR(10) NOT NULL,
  `LanguageId` INT NOT NULL,
  `Logo` VARCHAR(100) NULL,
  `RunningYearId` INT NOT NULL,
  `Location` VARCHAR(50) NULL,
  `Facebook` VARCHAR(100) NULL,
  `Twitter` VARCHAR(100) NULL,
  `Linkedin` VARCHAR(100) NULL,
  `GooglePlus` VARCHAR(100) NULL,
  `Youtube` VARCHAR(100) NULL,
  `Instagram` VARCHAR(100) NULL,
  `Pinterest` VARCHAR(100) NULL,
  `Footer` VARCHAR(500) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Notice` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(100) NOT NULL,
  `PublishDate` DATETIME NOT NULL,
  `NoticeForRoleId` INT NOT NULL,
  `Details` VARCHAR(1000) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Income` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `IncomeHeadId` INT NOT NULL,
  `PaymentMethodId` INT NOT NULL,
  `Amount` DECIMAL(18,2) NOT NULL,
  `Dated` DATETIME NOT NULL,
  `RunningYearId` INT NOT NULL,
  `Note` VARCHAR(100) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Event` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EventTitle` VARCHAR(100) NOT NULL,
  `EventForRoleId` INT NOT NULL,
  `EventPlace` VARCHAR(100) NOT NULL,
  `FromDate` DATETIME NOT NULL,
  `ToDate` DATETIME NOT NULL,
  `EventImage` VARCHAR(100) NULL,
  `Details` VARCHAR(1000) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Hostel` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `HostelName` VARCHAR(100) NOT NULL,
  `HostelTypeId` INT NOT NULL,
  `Address` VARCHAR(200) NOT NULL,
  `ContactNumber` VARCHAR(15) NULL,
  `Note` VARCHAR(200) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `HostelRoom` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `HostalId` INT NOT NULL,
  `RoomNo` VARCHAR(100) NOT NULL,
  `IsAC` TINYINT(1) NOT NULL,
  `TotalSeat` INT NOT NULL,
  `PricePerSeat` DECIMAL(18,2) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Classes` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ClassName` VARCHAR(100) NOT NULL,
  `AliasName` VARCHAR(100) NULL,
  `TeacherId` INT NOT NULL,
  `MonthlyTutionFee` DECIMAL(18,2) NOT NULL,
  `AdmissionFee` DECIMAL(18,2) NOT NULL,
  `ExamFee` DECIMAL(18,2) NOT NULL,
  `CertificateFee` DECIMAL(18,2) NOT NULL,
  `Note` VARCHAR(500) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserAttendance` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NOT NULL,
  `IsPresent` TINYINT(1) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MenuPermission` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `MenuId` INT NULL,
  `RoleId` INT NOT NULL,
  `UserId` INT NULL,
  `SortOrder` INT NULL,
  `IsCreate` TINYINT(1) NOT NULL,
  `IsRead` TINYINT(1) NOT NULL,
  `IsUpdate` TINYINT(1) NOT NULL,
  `IsDelete` TINYINT(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `RoleUser` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `RoleId` INT NOT NULL,
  `UserId` INT NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Section` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ClassId` INT NOT NULL,
  `SectionName` VARCHAR(50) NOT NULL,
  `TeacherId` INT NOT NULL,
  `Note` VARCHAR(500) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Subject` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SubjectName` VARCHAR(100) NOT NULL,
  `SubjectCode` VARCHAR(50) NULL,
  `AuthorName` VARCHAR(100) NULL,
  `SubjectTypeId` INT NOT NULL,
  `ClassId` INT NOT NULL,
  `TeacherId` INT NOT NULL,
  `PassMark` VARCHAR(50) NULL,
  `FullMark` VARCHAR(50) NULL,
  `Note` VARCHAR(200) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Assignment` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AssignmentTitle` VARCHAR(100) NOT NULL,
  `ClassId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `Deadline` DATETIME NOT NULL,
  `AssignmentFile` VARCHAR(100) NULL,
  `Note` VARCHAR(500) NULL,
  `RunningYearId` INT NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamSuggestion` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SuggestionTitle` VARCHAR(100) NOT NULL,
  `ExamTermId` INT NOT NULL,
  `ClassId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `Suggestion` VARCHAR(100) NULL,
  `Note` VARCHAR(500) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamSchedule` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExamTermId` INT NOT NULL,
  `ClassId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `ExamDate` DATETIME NOT NULL,
  `StartTime` DATETIME NOT NULL,
  `EndTime` DATETIME NOT NULL,
  `RoomNumber` VARCHAR(100) NOT NULL,
  `Note` VARCHAR(200) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ClassRoutine` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ClassId` INT NOT NULL,
  `SectionId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `TeacherId` INT NOT NULL,
  `DayId` INT NOT NULL,
  `StartTime` DATETIME NOT NULL,
  `EndTime` DATETIME NOT NULL,
  `RoomNumber` VARCHAR(50) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Student` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FullName` VARCHAR(100) NOT NULL,
  `GuardianId` INT NOT NULL,
  `PhoneNumber` VARCHAR(15) NOT NULL,
  `DateOfBirth` DATETIME NOT NULL,
  `Address1` VARCHAR(200) NULL,
  `Address2` VARCHAR(200) NULL,
  `Religion` VARCHAR(100) NULL,
  `RoleId` INT NOT NULL,
  `Email` VARCHAR(50) NOT NULL,
  `Password` VARCHAR(100) NOT NULL,
  `ProfilePicture` VARCHAR(100) NULL,
  `GenderId` INT NOT NULL,
  `BloodGroup` VARCHAR(20) NULL,
  `ClassId` INT NOT NULL,
  `SectionId` INT NOT NULL,
  `RollNumber` VARCHAR(100) NOT NULL,
  `RegistrationNo` VARCHAR(100) NULL,
  `Discount` DECIMAL(18,2) NULL,
  `About` VARCHAR(500) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Syllabus` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(100) NOT NULL,
  `ClassId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `SyllabusFile` VARCHAR(100) NULL,
  `ExtraNote` VARCHAR(500) NULL,
  `RunningYearId` INT NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TransportMember` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TransportRouteId` INT NOT NULL,
  `UserId` INT NULL,
  `StudentId` INT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `StudentAttendance` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StudentId` INT NOT NULL,
  `IsPresent` TINYINT(1) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MyDocument` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NULL,
  `StudentId` INT NULL,
  `Title` VARCHAR(100) NULL,
  `FileName` VARCHAR(100) NULL,
  `FileExtension` VARCHAR(10) NULL,
  `FileSize` DECIMAL(18,2) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamAttendance` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StudentId` INT NOT NULL,
  `ExamTermId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `IsPresent` TINYINT(1) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExamMark` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StudentId` INT NOT NULL,
  `ExamTermId` INT NOT NULL,
  `ClassId` INT NOT NULL,
  `SubjectId` INT NOT NULL,
  `SectionId` INT NOT NULL,
  `Mark` DECIMAL(18,2) NOT NULL,
  `MarkObtain` DECIMAL(18,2) NOT NULL,
  `ExamGradeId` INT NOT NULL,
  `Remark` VARCHAR(100) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Invoice` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FromSchool` VARCHAR(500) NOT NULL,
  `ToStudentId` INT NOT NULL,
  `Dated` DATETIME NOT NULL,
  `PaymentMethodId` INT NULL,
  `SubTotal` DECIMAL(18,2) NULL,
  `Discount` DECIMAL(18,2) NULL,
  `PaymentStatus` VARCHAR(100) NULL,
  `DueAmount` DECIMAL(18,2) NULL,
  `Total` DECIMAL(18,2) NULL,
  `FeesHead` VARCHAR(100) NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `HostelMember` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `HostelRoomId` INT NOT NULL,
  `UserId` INT NULL,
  `StudentId` INT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LibraryMember` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `LibraryId` VARCHAR(100) NOT NULL,
  `UserId` INT NULL,
  `StudentId` INT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Promotion` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StudentId` INT NOT NULL,
  `RunningSessionId` INT NOT NULL,
  `PromoteToSessionId` INT NOT NULL,
  `CurrentClassId` INT NOT NULL,
  `PromoteToClassId` INT NOT NULL,
  `PromoteToSectionId` INT NOT NULL,
  `ExamMarkId` INT NOT NULL,
  `NextRollNumber` VARCHAR(100) NOT NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LibraryIssueAndReturn` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `LibraryBookId` INT NOT NULL,
  `LibraryMemberId` INT NOT NULL,
  `IssueDate` DATETIME NOT NULL,
  `DueDate` DATETIME NOT NULL,
  `ReturnDate` DATETIME NULL,
  `AddedBy` INT NULL,
  `DateAdded` DATETIME NULL,
  `ModifiedBy` INT NULL,
  `DateModified` DATETIME NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE `AppSetting` ADD CONSTRAINT `FK_dbo.AppSetting_dbo.Language_LanguageId` FOREIGN KEY (`LanguageId`) REFERENCES `Language` (`Id`);
ALTER TABLE `AppSetting` ADD CONSTRAINT `FK_dbo.AppSetting_dbo.SessionYear_RunningYearId` FOREIGN KEY (`RunningYearId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Assignment` ADD CONSTRAINT `FK_dbo.Assignment_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Assignment` ADD CONSTRAINT `FK_dbo.Assignment_dbo.SessionYear_RunningYearId` FOREIGN KEY (`RunningYearId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Assignment` ADD CONSTRAINT `FK_dbo.Assignment_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `Classes` ADD CONSTRAINT `FK_dbo.Classes_dbo.User_TeacherId` FOREIGN KEY (`TeacherId`) REFERENCES `User` (`Id`);
ALTER TABLE `ClassRoutine` ADD CONSTRAINT `FK_dbo.ClassRoutine_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`) ON DELETE CASCADE;
ALTER TABLE `ClassRoutine` ADD CONSTRAINT `FK_dbo.ClassRoutine_dbo.MDay_DayId` FOREIGN KEY (`DayId`) REFERENCES `MDay` (`Id`);
ALTER TABLE `ClassRoutine` ADD CONSTRAINT `FK_dbo.ClassRoutine_dbo.Section_SectionId` FOREIGN KEY (`SectionId`) REFERENCES `Section` (`Id`);
ALTER TABLE `ClassRoutine` ADD CONSTRAINT `FK_dbo.ClassRoutine_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `ClassRoutine` ADD CONSTRAINT `FK_dbo.ClassRoutine_dbo.User_TeacherId` FOREIGN KEY (`TeacherId`) REFERENCES `User` (`Id`);
ALTER TABLE `EmailAttachment` ADD CONSTRAINT `FK_dbo.EmailAttachment_dbo.EmailMessage_EmailMessageId` FOREIGN KEY (`EmailMessageId`) REFERENCES `EmailMessage` (`Id`) ON DELETE CASCADE;
ALTER TABLE `EmailMember` ADD CONSTRAINT `FK_dbo.EmailMember_dbo.EmailMessage_EmailMessageId` FOREIGN KEY (`EmailMessageId`) REFERENCES `EmailMessage` (`Id`);
ALTER TABLE `Event` ADD CONSTRAINT `FK_dbo.Event_dbo.Role_EventForRoleId` FOREIGN KEY (`EventForRoleId`) REFERENCES `Role` (`Id`);
ALTER TABLE `ExamAttendance` ADD CONSTRAINT `FK_dbo.ExamAttendance_dbo.ExamTerm_ExamTermId` FOREIGN KEY (`ExamTermId`) REFERENCES `ExamTerm` (`Id`) ON DELETE CASCADE;
ALTER TABLE `ExamAttendance` ADD CONSTRAINT `FK_dbo.ExamAttendance_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `ExamAttendance` ADD CONSTRAINT `FK_dbo.ExamAttendance_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.ExamGrade_ExamGradeId` FOREIGN KEY (`ExamGradeId`) REFERENCES `ExamGrade` (`Id`);
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.ExamTerm_ExamTermId` FOREIGN KEY (`ExamTermId`) REFERENCES `ExamTerm` (`Id`) ON DELETE CASCADE;
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.Section_SectionId` FOREIGN KEY (`SectionId`) REFERENCES `Section` (`Id`);
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `ExamMark` ADD CONSTRAINT `FK_dbo.ExamMark_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `ExamSchedule` ADD CONSTRAINT `FK_dbo.ExamSchedule_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `ExamSchedule` ADD CONSTRAINT `FK_dbo.ExamSchedule_dbo.ExamTerm_ExamTermId` FOREIGN KEY (`ExamTermId`) REFERENCES `ExamTerm` (`Id`) ON DELETE CASCADE;
ALTER TABLE `ExamSchedule` ADD CONSTRAINT `FK_dbo.ExamSchedule_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `ExamSuggestion` ADD CONSTRAINT `FK_dbo.ExamSuggestion_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `ExamSuggestion` ADD CONSTRAINT `FK_dbo.ExamSuggestion_dbo.ExamTerm_ExamTermId` FOREIGN KEY (`ExamTermId`) REFERENCES `ExamTerm` (`Id`) ON DELETE CASCADE;
ALTER TABLE `ExamSuggestion` ADD CONSTRAINT `FK_dbo.ExamSuggestion_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `ExamTerm` ADD CONSTRAINT `FK_dbo.ExamTerm_dbo.SessionYear_RunningYearId` FOREIGN KEY (`RunningYearId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Expense` ADD CONSTRAINT `FK_dbo.Expense_dbo.LedgerHead_ExpenseHeadId` FOREIGN KEY (`ExpenseHeadId`) REFERENCES `LedgerHead` (`Id`);
ALTER TABLE `Expense` ADD CONSTRAINT `FK_dbo.Expense_dbo.PaymentMethod_PaymentMethodId` FOREIGN KEY (`PaymentMethodId`) REFERENCES `PaymentMethod` (`Id`);
ALTER TABLE `Guardian` ADD CONSTRAINT `FK_dbo.Guardian_dbo.GuardianRelation_GuardianRelationId` FOREIGN KEY (`GuardianRelationId`) REFERENCES `GuardianRelation` (`Id`);
ALTER TABLE `Guardian` ADD CONSTRAINT `FK_dbo.Guardian_dbo.Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Role` (`Id`);
ALTER TABLE `Hostel` ADD CONSTRAINT `FK_dbo.Hostel_dbo.HostelType_HostelTypeId` FOREIGN KEY (`HostelTypeId`) REFERENCES `HostelType` (`Id`);
ALTER TABLE `HostelMember` ADD CONSTRAINT `FK_dbo.HostelMember_dbo.HostelRoom_HostelRoomId` FOREIGN KEY (`HostelRoomId`) REFERENCES `HostelRoom` (`Id`) ON DELETE CASCADE;
ALTER TABLE `HostelMember` ADD CONSTRAINT `FK_dbo.HostelMember_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `HostelMember` ADD CONSTRAINT `FK_dbo.HostelMember_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`);
ALTER TABLE `HostelRoom` ADD CONSTRAINT `FK_dbo.HostelRoom_dbo.Hostel_HostalId` FOREIGN KEY (`HostalId`) REFERENCES `Hostel` (`Id`);
ALTER TABLE `Income` ADD CONSTRAINT `FK_dbo.Income_dbo.LedgerHead_IncomeHeadId` FOREIGN KEY (`IncomeHeadId`) REFERENCES `LedgerHead` (`Id`);
ALTER TABLE `Income` ADD CONSTRAINT `FK_dbo.Income_dbo.PaymentMethod_PaymentMethodId` FOREIGN KEY (`PaymentMethodId`) REFERENCES `PaymentMethod` (`Id`);
ALTER TABLE `Income` ADD CONSTRAINT `FK_dbo.Income_dbo.SessionYear_RunningYearId` FOREIGN KEY (`RunningYearId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Invoice` ADD CONSTRAINT `FK_dbo.Invoice_dbo.PaymentMethod_PaymentMethodId` FOREIGN KEY (`PaymentMethodId`) REFERENCES `PaymentMethod` (`Id`);
ALTER TABLE `Invoice` ADD CONSTRAINT `FK_dbo.Invoice_dbo.Student_ToStudentId` FOREIGN KEY (`ToStudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `LedgerHead` ADD CONSTRAINT `FK_dbo.LedgerHead_dbo.LedgerHead_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `LedgerHead` (`Id`);
ALTER TABLE `LibraryIssueAndReturn` ADD CONSTRAINT `FK_dbo.LibraryIssueAndReturn_dbo.LibraryBook_LibraryBookId` FOREIGN KEY (`LibraryBookId`) REFERENCES `LibraryBook` (`Id`);
ALTER TABLE `LibraryIssueAndReturn` ADD CONSTRAINT `FK_dbo.LibraryIssueAndReturn_dbo.LibraryMember_LibraryMemberId` FOREIGN KEY (`LibraryMemberId`) REFERENCES `LibraryMember` (`Id`);
ALTER TABLE `LibraryMember` ADD CONSTRAINT `FK_dbo.LibraryMember_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `LibraryMember` ADD CONSTRAINT `FK_dbo.LibraryMember_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`);
ALTER TABLE `Menu` ADD CONSTRAINT `FK_dbo.Menu_dbo.Menu_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `Menu` (`Id`);
ALTER TABLE `MenuPermission` ADD CONSTRAINT `FK_dbo.MenuPermission_dbo.Menu_MenuId` FOREIGN KEY (`MenuId`) REFERENCES `Menu` (`Id`);
ALTER TABLE `MenuPermission` ADD CONSTRAINT `FK_dbo.MenuPermission_dbo.Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Role` (`Id`) ON DELETE CASCADE;
ALTER TABLE `MenuPermission` ADD CONSTRAINT `FK_dbo.MenuPermission_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`);
ALTER TABLE `MyDocument` ADD CONSTRAINT `FK_dbo.MyDocument_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `MyDocument` ADD CONSTRAINT `FK_dbo.MyDocument_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`);
ALTER TABLE `Notice` ADD CONSTRAINT `FK_dbo.Notice_dbo.Role_NoticeForRoleId` FOREIGN KEY (`NoticeForRoleId`) REFERENCES `Role` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.Classes_CurrentClassId` FOREIGN KEY (`CurrentClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.Classes_PromoteToClassId` FOREIGN KEY (`PromoteToClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.ExamMark_ExamMarkId` FOREIGN KEY (`ExamMarkId`) REFERENCES `ExamMark` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.Section_PromoteToSectionId` FOREIGN KEY (`PromoteToSectionId`) REFERENCES `Section` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.SessionYear_PromoteToSessionId` FOREIGN KEY (`PromoteToSessionId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.SessionYear_RunningSessionId` FOREIGN KEY (`RunningSessionId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Promotion` ADD CONSTRAINT `FK_dbo.Promotion_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `RoleUser` ADD CONSTRAINT `FK_dbo.RoleUser_dbo.Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Role` (`Id`) ON DELETE CASCADE;
ALTER TABLE `RoleUser` ADD CONSTRAINT `FK_dbo.RoleUser_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`) ON DELETE CASCADE;
ALTER TABLE `SalaryPayment` ADD CONSTRAINT `FK_dbo.SalaryPayment_dbo.LedgerHead_ExpenseId` FOREIGN KEY (`ExpenseId`) REFERENCES `LedgerHead` (`Id`);
ALTER TABLE `SalaryPayment` ADD CONSTRAINT `FK_dbo.SalaryPayment_dbo.PaymentMethod_PaymentMethodId` FOREIGN KEY (`PaymentMethodId`) REFERENCES `PaymentMethod` (`Id`);
ALTER TABLE `SalaryPayment` ADD CONSTRAINT `FK_dbo.SalaryPayment_dbo.SalaryGrade_SalaryGradeId` FOREIGN KEY (`SalaryGradeId`) REFERENCES `SalaryGrade` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Section` ADD CONSTRAINT `FK_dbo.Section_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Section` ADD CONSTRAINT `FK_dbo.Section_dbo.User_TeacherId` FOREIGN KEY (`TeacherId`) REFERENCES `User` (`Id`);
ALTER TABLE `Student` ADD CONSTRAINT `FK_dbo.Student_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`);
ALTER TABLE `Student` ADD CONSTRAINT `FK_dbo.Student_dbo.Gender_GenderId` FOREIGN KEY (`GenderId`) REFERENCES `Gender` (`Id`);
ALTER TABLE `Student` ADD CONSTRAINT `FK_dbo.Student_dbo.Guardian_GuardianId` FOREIGN KEY (`GuardianId`) REFERENCES `Guardian` (`Id`);
ALTER TABLE `Student` ADD CONSTRAINT `FK_dbo.Student_dbo.Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Role` (`Id`);
ALTER TABLE `Student` ADD CONSTRAINT `FK_dbo.Student_dbo.Section_SectionId` FOREIGN KEY (`SectionId`) REFERENCES `Section` (`Id`);
ALTER TABLE `StudentAttendance` ADD CONSTRAINT `FK_dbo.StudentAttendance_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Subject` ADD CONSTRAINT `FK_dbo.Subject_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Subject` ADD CONSTRAINT `FK_dbo.Subject_dbo.SubjectType_SubjectTypeId` FOREIGN KEY (`SubjectTypeId`) REFERENCES `SubjectType` (`Id`);
ALTER TABLE `Subject` ADD CONSTRAINT `FK_dbo.Subject_dbo.User_TeacherId` FOREIGN KEY (`TeacherId`) REFERENCES `User` (`Id`);
ALTER TABLE `Syllabus` ADD CONSTRAINT `FK_dbo.Syllabus_dbo.Classes_ClassId` FOREIGN KEY (`ClassId`) REFERENCES `Classes` (`Id`) ON DELETE CASCADE;
ALTER TABLE `Syllabus` ADD CONSTRAINT `FK_dbo.Syllabus_dbo.SessionYear_RunningYearId` FOREIGN KEY (`RunningYearId`) REFERENCES `SessionYear` (`Id`);
ALTER TABLE `Syllabus` ADD CONSTRAINT `FK_dbo.Syllabus_dbo.Subject_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subject` (`Id`);
ALTER TABLE `TransportMember` ADD CONSTRAINT `FK_dbo.TransportMember_dbo.Student_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `Student` (`Id`);
ALTER TABLE `TransportMember` ADD CONSTRAINT `FK_dbo.TransportMember_dbo.TransportRoute_TransportRouteId` FOREIGN KEY (`TransportRouteId`) REFERENCES `TransportRoute` (`Id`) ON DELETE CASCADE;
ALTER TABLE `TransportMember` ADD CONSTRAINT `FK_dbo.TransportMember_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`);
ALTER TABLE `User` ADD CONSTRAINT `FK_dbo.User_dbo.Designation_DesignationId` FOREIGN KEY (`DesignationId`) REFERENCES `Designation` (`Id`);
ALTER TABLE `User` ADD CONSTRAINT `FK_dbo.User_dbo.Gender_GenderId` FOREIGN KEY (`GenderId`) REFERENCES `Gender` (`Id`);
ALTER TABLE `User` ADD CONSTRAINT `FK_dbo.User_dbo.Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Role` (`Id`);
ALTER TABLE `User` ADD CONSTRAINT `FK_dbo.User_dbo.SalaryGrade_SalaryGradeId` FOREIGN KEY (`SalaryGradeId`) REFERENCES `SalaryGrade` (`Id`);
ALTER TABLE `User` ADD CONSTRAINT `FK_dbo.User_dbo.SalaryType_SalaryTypeId` FOREIGN KEY (`SalaryTypeId`) REFERENCES `SalaryType` (`Id`);
ALTER TABLE `UserAttendance` ADD CONSTRAINT `FK_dbo.UserAttendance_dbo.User_UserId` FOREIGN KEY (`UserId`) REFERENCES `User` (`Id`) ON DELETE CASCADE;

-- This file contains schema only. Starter records are not included.
-- Review MySQL column/index/FK behavior and application compatibility before relying on it.