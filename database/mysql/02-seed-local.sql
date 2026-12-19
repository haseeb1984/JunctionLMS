-- LOCAL DEVELOPMENT ONLY. Do not use these demo credentials in production.
-- Import after database/mysql/01-create-schema.sql into dbseekergatewayschool.
-- This script is idempotent for the fixed IDs used by this local seed.
USE `dbseekergatewayschool`;

START TRANSACTION;

INSERT INTO `Role` (`Id`, `RoleName`, `IsActive`) VALUES
(1,'Super Admin',1),(2,'Admin',1),(3,'Guardian',1),(4,'Student',1),
(5,'Teacher',1),(6,'Accountant',1),(7,'Librarian',1),(8,'Receptioniast',1),
(9,'Staff',1),(10,'Servent',1),(11,'Office Management',1),(12,'Clark',1),
(13,'Marketing',1),(14,'Office Assistant',1)
ON DUPLICATE KEY UPDATE `RoleName`=VALUES(`RoleName`), `IsActive`=VALUES(`IsActive`);

INSERT INTO `Gender` (`Id`, `Name`) VALUES (1,'Male'),(2,'Female')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);

INSERT INTO `Designation` (`Id`, `Name`) VALUES
(1,'Office Management'),(2,'Clark'),(3,'Marketing'),(4,'Office Assistant'),
(5,'Servent'),(6,'Accountant'),(7,'Librarian'),(8,'Teacher')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);

INSERT INTO `SalaryType` (`Id`, `Name`) VALUES (1,'Monthly'),(2,'Hourly')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);

INSERT INTO `SalaryGrade`
(`Id`,`Name`,`BasicSalary`,`HouseRent`,`TransportAllowance`,`MedicalAllowance`,`OverTimeHourlyRate`,`ProvidentFund`,`HourlyRate`,`TotalAllowance`,`TotalDeduction`,`GrossSalary`,`NetSalary`,`ShortNote`)
VALUES
(1,'Grade A',25000.00,5000.00,5000.00,5000.00,500.00,10000.00,1000.00,NULL,NULL,NULL,NULL,'Local demo seed'),
(2,'Grade B',20000.00,4000.00,4000.00,4000.00,400.00,8000.00,800.00,NULL,NULL,NULL,NULL,'Local demo seed')
ON DUPLICATE KEY UPDATE
`Name`=VALUES(`Name`), `BasicSalary`=VALUES(`BasicSalary`), `HourlyRate`=VALUES(`HourlyRate`);

-- Bootstrap the minimum reference data required by AppSetting.
-- Preserve any existing language/session records and never overwrite a configured school.
INSERT INTO `Language` (`Id`, `Name`) VALUES (1, 'English')
ON DUPLICATE KEY UPDATE `Name`=`Name`;

INSERT INTO `SessionYear` (`Id`, `Name`, `Details`, `IsRunning`)
VALUES (1, '2026-2027', 'Local development session', 1)
ON DUPLICATE KEY UPDATE `Name`=`Name`;

-- AppSetting requires LanguageId and RunningYearId; create a demo-only default
-- only when the table has no row. The admin can replace it from /AppSetting.
INSERT INTO `AppSetting`
(`Id`, `SchoolName`, `Address`, `Phone`, `Fax`, `Email`,
 `Currency`, `CurrencySymbol`, `LanguageId`, `Logo`, `RunningYearId`,
 `Location`, `Facebook`, `Twitter`, `Linkedin`, `GooglePlus`,
 `Youtube`, `Instagram`, `Pinterest`, `Footer`)
SELECT
  1, 'Local Demo School', 'Local development', '0000000000', NULL,
  'admin.local@example.test', 'Pakistani Rupee', 'Rs.', 1, NULL, 1,
  'Local development', NULL, NULL, NULL, NULL, NULL, NULL, NULL,
  'Local development only'
WHERE NOT EXISTS (SELECT 1 FROM `AppSetting`);

-- Fixed local-only account. RoleId and RoleUser.RoleId both use Super Admin (1),
-- avoiding the mismatch in the original SQL Server dump.
INSERT INTO `User`
(`Id`,`UserName`,`Password`,`FullName`,`DesignationId`,`Phone`,`Address1`,`Address2`,
 `GenderId`,`BloodGroup`,`Religion`,`RoleId`,`Email`,`DateOfBirth`,`DateOfJoining`,
 `ProfilePicture`,`Resume`,`SalaryGradeId`,`SalaryTypeId`,`CanLogin`,`IsActive`)
VALUES
(1,'admin','admin','Local Demo Administrator',1,'0000000000','Local development',NULL,
 1,NULL,NULL,1,'admin.local@example.test','1990-01-01 00:00:00',CURRENT_TIMESTAMP,
 NULL,NULL,1,1,1,1)
ON DUPLICATE KEY UPDATE
`UserName`=VALUES(`UserName`), `Password`=VALUES(`Password`), `FullName`=VALUES(`FullName`),
`RoleId`=VALUES(`RoleId`), `CanLogin`=VALUES(`CanLogin`), `IsActive`=VALUES(`IsActive`);

INSERT INTO `RoleUser` (`Id`,`RoleId`,`UserId`) VALUES (1,1,1)
ON DUPLICATE KEY UPDATE `RoleId`=VALUES(`RoleId`), `UserId`=VALUES(`UserId`);


-- Bootstrap a minimal Super Admin navigation. The legacy schema dump is schema-only,
-- so Menu and MenuPermission would otherwise remain empty and hide all sidebar items.
INSERT INTO `Menu` (`Id`,`MenuText`,`MenuURL`,`ParentId`,`SortOrder`,`MenuIcon`) VALUES
(1,'App Settings','AppSetting',NULL,10,'<i class="fa fa-cogs"></i>'),
(2,'Roles','Role',NULL,20,'<i class="fa fa-users"></i>'),
(3,'Users','User',NULL,30,'<i class="fa fa-user"></i>'),
(4,'Menu Setup','Menu',NULL,40,'<i class="fa fa-list"></i>'),
(5,'Menu Permissions','MenuPermission',NULL,50,'<i class="fa fa-lock"></i>')
ON DUPLICATE KEY UPDATE
`MenuText`=VALUES(`MenuText`), `MenuURL`=VALUES(`MenuURL`),
`ParentId`=VALUES(`ParentId`), `SortOrder`=VALUES(`SortOrder`), `MenuIcon`=VALUES(`MenuIcon`);

-- Give the local Super Admin full CRUD access to the seeded navigation.
INSERT INTO `MenuPermission`
(`MenuId`,`RoleId`,`UserId`,`SortOrder`,`IsCreate`,`IsRead`,`IsUpdate`,`IsDelete`)
SELECT m.`Id`, 1, NULL, m.`SortOrder`, 1, 1, 1, 1
FROM `Menu` m
WHERE m.`Id` IN (1,2,3,4,5)
AND NOT EXISTS (
  SELECT 1 FROM `MenuPermission` p
  WHERE p.`MenuId`=m.`Id` AND p.`RoleId`=1 AND p.`UserId` IS NULL
);

COMMIT;

-- Verify:
SELECT `Id`,`UserName`,`RoleId`,`CanLogin`,`IsActive` FROM `User` WHERE `Id`=1;
SELECT `Id`,`RoleId`,`UserId` FROM `RoleUser` WHERE `UserId`=1;
