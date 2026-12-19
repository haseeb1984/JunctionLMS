-- Junction School full local demo dataset.
-- LOCAL DEMO ONLY. Back up the database first. Does not delete existing rows.
-- Run AFTER 02-seed-local.sql in phpMyAdmin against dbseekergatewayschool.
-- Fixed IDs make the script repeatable. School logo is deliberately preserved.
USE `dbseekergatewayschool`;
SET NAMES utf8mb4;
START TRANSACTION;

-- Reference / lookup data
INSERT INTO `Role` (`Id`,`RoleName`,`IsActive`) VALUES
(1,'Super Admin',1),(2,'Admin',1),(3,'Guardian',1),(4,'Student',1),
(5,'Teacher',1),(6,'Accountant',1),(7,'Librarian',1),(8,'Receptioniast',1),
(9,'Staff',1),(10,'Servent',1),(11,'Office Management',1),(12,'Clark',1),
(13,'Marketing',1),(14,'Office Assistant',1)
ON DUPLICATE KEY UPDATE `RoleName`=VALUES(`RoleName`),`IsActive`=1;

INSERT INTO `Gender` (`Id`,`Name`) VALUES (1,'Male'),(2,'Female')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `Language` (`Id`,`Name`) VALUES (1,'English')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `SessionYear` (`Id`,`Name`,`Details`,`IsRunning`) VALUES
(1,'2026-2027','Junction School demo academic year',1),
(2,'2025-2026','Previous demo academic year',0)
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`),`Details`=VALUES(`Details`),`IsRunning`=VALUES(`IsRunning`);
INSERT INTO `Designation` (`Id`,`Name`) VALUES
(1,'Administrator'),(2,'School Admin'),(3,'Teacher'),(4,'Accountant'),
(5,'Librarian'),(6,'Receptionist'),(7,'General Staff'),(8,'Support Staff'),
(9,'Office Manager'),(10,'Clerk'),(11,'Marketing Officer'),(12,'Office Assistant')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `SalaryType` (`Id`,`Name`) VALUES (1,'Monthly'),(2,'Hourly')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `SalaryGrade`
(`Id`,`Name`,`BasicSalary`,`HouseRent`,`TransportAllowance`,`MedicalAllowance`,`OverTimeHourlyRate`,`ProvidentFund`,`HourlyRate`,`TotalAllowance`,`TotalDeduction`,`GrossSalary`,`NetSalary`,`ShortNote`)
VALUES (1,'Demo Grade A',45000,9000,3000,2000,250,0,300,NULL,NULL,NULL,NULL,'Junction School demo'),
(2,'Demo Grade B',30000,6000,2000,1500,200,0,250,NULL,NULL,NULL,NULL,'Junction School demo')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`),`BasicSalary`=VALUES(`BasicSalary`),`HourlyRate`=VALUES(`HourlyRate`);
INSERT INTO `GuardianRelation` (`Id`,`Name`) VALUES (1,'Father'),(2,'Mother'),(3,'Guardian')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `SubjectType` (`Id`,`Name`) VALUES (1,'Core'),(2,'Optional')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `MDay` (`Id`,`Name`) VALUES (1,'Monday'),(2,'Tuesday'),(3,'Wednesday'),(4,'Thursday'),(5,'Friday'),(6,'Saturday'),(7,'Sunday')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `PaymentMethod` (`Id`,`Name`) VALUES (1,'Cash'),(2,'Bank Transfer'),(3,'Online')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `HostelType` (`Id`,`Name`) VALUES (1,'Boys Hostel'),(2,'Girls Hostel')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`);
INSERT INTO `ExamGrade` (`Id`,`GradeName`,`GradePoint`,`MarkFrom`,`MarkTo`,`Note`) VALUES
(1,'A+',4.0,90,100,'Excellent'),(2,'A',3.7,80,89.99,'Very good'),
(3,'B',3.0,70,79.99,'Good'),(4,'C',2.0,60,69.99,'Satisfactory'),
(5,'F',0,0,59.99,'Needs improvement')
ON DUPLICATE KEY UPDATE `GradeName`=VALUES(`GradeName`),`MarkFrom`=VALUES(`MarkFrom`),`MarkTo`=VALUES(`MarkTo`);
INSERT INTO `FeesHead` (`Id`,`Name`,`Amount`,`Note`) VALUES
(1,'Monthly Tuition',5000,'Monthly demo tuition'),(2,'Admission Fee',10000,'One-time demo fee'),
(3,'Examination Fee',1500,'Per exam term'),(4,'Computer Lab',500,'Monthly lab fee')
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`),`Amount`=VALUES(`Amount`);
INSERT INTO `LedgerHead` (`Id`,`Head`,`Note`,`ParentId`) VALUES
(1,'Income','Demo income ledger',NULL),(2,'Tuition Income','Tuition receipts',1),
(3,'Expenses','Demo expense ledger',NULL),(4,'Staff Salary','Monthly salary expense',3),
(5,'School Supplies','Stationery and supplies',3)
ON DUPLICATE KEY UPDATE `Head`=VALUES(`Head`),`Note`=VALUES(`Note`),`ParentId`=VALUES(`ParentId`);

-- Staff accounts. Demo password is the literal string shown in the login list below.
INSERT INTO `User`
(`Id`,`UserName`,`Password`,`FullName`,`DesignationId`,`Phone`,`Address1`,`Address2`,`GenderId`,`BloodGroup`,`Religion`,`RoleId`,`Email`,`DateOfBirth`,`DateOfJoining`,`ProfilePicture`,`Resume`,`SalaryGradeId`,`SalaryTypeId`,`CanLogin`,`IsActive`)
VALUES
(1,'admin','admin','Junction Super Admin',1,'03000000001','Junction School',NULL,1,'B+','Not specified',1,'admin@junctionschool.test','1988-01-01','2026-01-01',NULL,NULL,1,1,1,1),
(2,'schooladmin','demo123','Ayesha Khan',2,'03000000002','Karachi',NULL,2,'A+','Not specified',2,'schooladmin@junctionschool.test','1990-03-12','2026-01-01',NULL,NULL,1,1,1,1),
(3,'teacher','demo123','Ahmed Raza',3,'03000000003','Karachi',NULL,1,'B+','Not specified',5,'teacher@junctionschool.test','1992-05-14','2026-01-05',NULL,NULL,1,1,1,1),
(4,'accountant','demo123','Sana Ali',4,'03000000004','Karachi',NULL,2,'A+','Not specified',6,'accountant@junctionschool.test','1991-08-20','2026-01-05',NULL,NULL,2,1,1,1),
(5,'librarian','demo123','Bilal Ahmed',5,'03000000005','Karachi',NULL,1,'O+','Not specified',7,'librarian@junctionschool.test','1993-04-10','2026-01-05',NULL,NULL,2,1,1,1),
(6,'reception','demo123','Hina Malik',6,'03000000006','Karachi',NULL,2,'B+','Not specified',8,'reception@junctionschool.test','1994-02-02','2026-01-05',NULL,NULL,2,1,1,1),
(7,'staff','demo123','Usman Iqbal',7,'03000000007','Karachi',NULL,1,'A+','Not specified',9,'staff@junctionschool.test','1995-07-09','2026-01-05',NULL,NULL,2,1,1,1),
(8,'servent','demo123','Nadeem Shah',8,'03000000008','Karachi',NULL,1,'O+','Not specified',10,'servent@junctionschool.test','1985-09-09','2026-01-05',NULL,NULL,2,1,1,1),
(9,'office.manager','demo123','Farah Siddiqui',9,'03000000009','Karachi',NULL,2,'AB+','Not specified',11,'office.manager@junctionschool.test','1989-11-11','2026-01-05',NULL,NULL,1,1,1,1),
(10,'clerk','demo123','Zain Abbas',10,'03000000010','Karachi',NULL,1,'B+','Not specified',12,'clerk@junctionschool.test','1994-12-12','2026-01-05',NULL,NULL,2,1,1,1),
(11,'marketing','demo123','Mehak Noor',11,'03000000011','Karachi',NULL,2,'A+','Not specified',13,'marketing@junctionschool.test','1993-06-16','2026-01-05',NULL,NULL,2,1,1,1),
(12,'office.assistant','demo123','Danish Tariq',12,'03000000012','Karachi',NULL,1,'O+','Not specified',14,'office.assistant@junctionschool.test','1996-10-18','2026-01-05',NULL,NULL,2,1,1,1)
ON DUPLICATE KEY UPDATE `UserName`=VALUES(`UserName`),`Password`=VALUES(`Password`),`FullName`=VALUES(`FullName`),`RoleId`=VALUES(`RoleId`),`CanLogin`=1,`IsActive`=1;

INSERT INTO `RoleUser` (`Id`,`RoleId`,`UserId`) VALUES
(1,1,1),(2,2,2),(3,5,3),(4,6,4),(5,7,5),(6,8,6),(7,9,7),(8,10,8),(9,11,9),(10,12,10),(11,13,11),(12,14,12)
ON DUPLICATE KEY UPDATE `RoleId`=VALUES(`RoleId`),`UserId`=VALUES(`UserId`);

-- School identity: retain the uploaded Logo value.
UPDATE `AppSetting` SET `SchoolName`='Junction School',`Address`='Main Campus, Karachi, Pakistan',
`Phone`='03001234567',`Email`='info@junctionschool.test',`Currency`='Pakistani Rupee',
`CurrencySymbol`='Rs.',`LanguageId`=1,`RunningYearId`=1,`Location`='Karachi',
`Footer`='Junction School | Demo environment' WHERE `Id`=1;

-- Guardian, classes, sections and students
INSERT INTO `Guardian`
(`Id`,`FullName`,`GuardianRelationId`,`PhoneNumber`,`Profession`,`Address1`,`Address2`,`Religion`,`RoleId`,`Email`,`Password`,`ProfilePicture`,`About`,`AddedBy`,`DateAdded`)
VALUES
(1,'Muhammad Salman',1,'03001112221','Business','Gulshan-e-Iqbal, Karachi',NULL,'Not specified',3,'guardian@junctionschool.test','demo123',NULL,'Demo parent account',1,NOW()),
(2,'Nadia Salman',2,'03001112222','Teacher','Gulshan-e-Iqbal, Karachi',NULL,'Not specified',3,'mother@junctionschool.test','demo123',NULL,'Demo parent account',1,NOW())
ON DUPLICATE KEY UPDATE `FullName`=VALUES(`FullName`),`PhoneNumber`=VALUES(`PhoneNumber`),`Email`=VALUES(`Email`),`Password`=VALUES(`Password`);

INSERT INTO `Classes` (`Id`,`ClassName`,`AliasName`,`TeacherId`,`MonthlyTutionFee`,`AdmissionFee`,`ExamFee`,`CertificateFee`,`Note`) VALUES
(1,'Class 5','Grade 5',3,5000,10000,1500,1000,'Primary demo class'),
(2,'Class 6','Grade 6',3,5500,10000,1500,1000,'Middle demo class')
ON DUPLICATE KEY UPDATE `ClassName`=VALUES(`ClassName`),`TeacherId`=VALUES(`TeacherId`),`MonthlyTutionFee`=VALUES(`MonthlyTutionFee`);
INSERT INTO `Section` (`Id`,`ClassId`,`SectionName`,`TeacherId`,`Note`) VALUES
(1,1,'A',3,'Class 5 section A'),(2,1,'B',3,'Class 5 section B'),(3,2,'A',3,'Class 6 section A')
ON DUPLICATE KEY UPDATE `ClassId`=VALUES(`ClassId`),`SectionName`=VALUES(`SectionName`),`TeacherId`=VALUES(`TeacherId`);
INSERT INTO `Student`
(`Id`,`FullName`,`GuardianId`,`PhoneNumber`,`DateOfBirth`,`Address1`,`Address2`,`Religion`,`RoleId`,`Email`,`Password`,`ProfilePicture`,`GenderId`,`BloodGroup`,`ClassId`,`SectionId`,`RollNumber`,`RegistrationNo`,`Discount`,`About`,`AddedBy`,`DateAdded`)
VALUES
(1,'Ali Salman',1,'03001112221','2015-04-12','Gulshan-e-Iqbal, Karachi',NULL,'Not specified',4,'student@junctionschool.test','demo123',NULL,1,'B+',1,1,'5-A-001','JS-2026-001',0,'Demo student account',1,NOW()),
(2,'Areeba Salman',2,'03001112222','2014-09-03','Gulshan-e-Iqbal, Karachi',NULL,'Not specified',4,'student2@junctionschool.test','demo123',NULL,2,'A+',1,1,'5-A-002','JS-2026-002',500,'Demo student account',1,NOW()),
(3,'Hamza Ahmed',1,'03001112223','2014-02-17','North Nazimabad, Karachi',NULL,'Not specified',4,'student3@junctionschool.test','demo123',NULL,1,'O+',2,3,'6-A-001','JS-2026-003',0,'Demo student account',1,NOW())
ON DUPLICATE KEY UPDATE `FullName`=VALUES(`FullName`),`ClassId`=VALUES(`ClassId`),`SectionId`=VALUES(`SectionId`),`RollNumber`=VALUES(`RollNumber`),`Password`=VALUES(`Password`);

INSERT INTO `Subject` (`Id`,`SubjectName`,`SubjectCode`,`AuthorName`,`SubjectTypeId`,`ClassId`,`TeacherId`,`PassMark`,`FullMark`,`Note`,`AddedBy`,`DateAdded`) VALUES
(1,'English','ENG-5','Oxford',1,1,3,'40','100','English language',1,NOW()),
(2,'Mathematics','MATH-5','School Board',1,1,3,'40','100','Mathematics',1,NOW()),
(3,'Science','SCI-5','School Board',1,1,3,'40','100','General science',1,NOW()),
(4,'Computer Studies','COMP-5','School Board',2,1,3,'40','100','Computer lab',1,NOW()),
(5,'English','ENG-6','Oxford',1,2,3,'40','100','English language',1,NOW())
ON DUPLICATE KEY UPDATE `SubjectName`=VALUES(`SubjectName`),`ClassId`=VALUES(`ClassId`),`TeacherId`=VALUES(`TeacherId`);

-- Attendance, timetable, exams, assignments and results
INSERT INTO `StudentAttendance` (`Id`,`StudentId`,`IsPresent`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,1,NOW()),(2,2,1,1,NOW()),(3,3,0,1,NOW())
ON DUPLICATE KEY UPDATE `StudentId`=VALUES(`StudentId`),`IsPresent`=VALUES(`IsPresent`);
INSERT INTO `UserAttendance` (`Id`,`UserId`,`IsPresent`,`AddedBy`,`DateAdded`) VALUES
(1,3,1,1,NOW()),(2,4,1,1,NOW()),(3,5,1,1,NOW())
ON DUPLICATE KEY UPDATE `UserId`=VALUES(`UserId`),`IsPresent`=VALUES(`IsPresent`);
INSERT INTO `ClassRoutine` (`Id`,`ClassId`,`SectionId`,`SubjectId`,`TeacherId`,`DayId`,`StartTime`,`EndTime`,`RoomNumber`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,1,3,1,'2026-10-26 08:00:00','2026-10-26 08:40:00','Room 5',1,NOW()),
(2,1,1,2,3,1,'2026-10-26 08:40:00','2026-10-26 09:20:00','Room 5',1,NOW()),
(3,1,1,3,3,2,'2026-10-27 08:00:00','2026-10-27 08:40:00','Room 5',1,NOW())
ON DUPLICATE KEY UPDATE `ClassId`=VALUES(`ClassId`),`SubjectId`=VALUES(`SubjectId`),`TeacherId`=VALUES(`TeacherId`);
INSERT INTO `ExamTerm` (`Id`,`ExamTitle`,`StartDate`,`Note`,`AddedBy`,`DateAdded`,`RunningYearId`) VALUES
(1,'Mid Term Examination','2026-11-10','Demo mid-term exams',1,NOW(),1),
(2,'Final Term Examination','2027-03-15','Demo final exams',1,NOW(),1)
ON DUPLICATE KEY UPDATE `ExamTitle`=VALUES(`ExamTitle`),`RunningYearId`=VALUES(`RunningYearId`);
INSERT INTO `ExamSchedule` (`Id`,`ExamTermId`,`ClassId`,`SubjectId`,`ExamDate`,`StartTime`,`EndTime`,`RoomNumber`,`Note`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,1,'2026-11-10','2026-11-10 09:00:00','2026-11-10 11:00:00','Exam Hall A','English paper',1,NOW()),
(2,1,1,2,'2026-11-11','2026-11-11 09:00:00','2026-11-11 11:00:00','Exam Hall A','Math paper',1,NOW())
ON DUPLICATE KEY UPDATE `ExamTermId`=VALUES(`ExamTermId`),`ExamDate`=VALUES(`ExamDate`);
INSERT INTO `ExamAttendance` (`Id`,`StudentId`,`ExamTermId`,`SubjectId`,`IsPresent`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,1,1,1,NOW()),(2,1,1,2,1,1,NOW()),(3,2,1,1,1,1,NOW())
ON DUPLICATE KEY UPDATE `StudentId`=VALUES(`StudentId`),`IsPresent`=VALUES(`IsPresent`);
INSERT INTO `ExamMark` (`Id`,`StudentId`,`ExamTermId`,`ClassId`,`SubjectId`,`SectionId`,`Mark`,`MarkObtain`,`ExamGradeId`,`Remark`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,1,1,1,100,92,1,'Excellent',1,NOW()),(2,1,1,1,2,1,100,85,2,'Very good',1,NOW()),
(3,2,1,1,1,1,100,78,3,'Good effort',1,NOW()),(4,2,1,1,2,1,100,88,2,'Very good',1,NOW())
ON DUPLICATE KEY UPDATE `Mark`=VALUES(`Mark`),`MarkObtain`=VALUES(`MarkObtain`),`ExamGradeId`=VALUES(`ExamGradeId`);
INSERT INTO `Assignment` (`Id`,`AssignmentTitle`,`ClassId`,`SubjectId`,`Deadline`,`AssignmentFile`,`Note`,`RunningYearId`,`AddedBy`,`DateAdded`) VALUES
(1,'English Essay','1','1','2026-11-05',NULL,'Write a one-page essay',1,3,NOW()),
(2,'Math Practice Sheet',1,2,'2026-11-06',NULL,'Complete exercises 1-10',1,3,NOW())
ON DUPLICATE KEY UPDATE `AssignmentTitle`=VALUES(`AssignmentTitle`),`Deadline`=VALUES(`Deadline`);
INSERT INTO `ExamSuggestion` (`Id`,`SuggestionTitle`,`ExamTermId`,`ClassId`,`SubjectId`,`Suggestion`,`Note`,`AddedBy`,`DateAdded`) VALUES
(1,'English revision topics',1,1,1,'Grammar, essay','Revise textbook chapters 1-5',3,NOW()),
(2,'Math revision topics',1,1,2,'Fractions, decimals','Practice all worked examples',3,NOW())
ON DUPLICATE KEY UPDATE `SuggestionTitle`=VALUES(`SuggestionTitle`),`Suggestion`=VALUES(`Suggestion`);

-- Fees, income, expense, invoice and salary
INSERT INTO `Invoice` (`Id`,`FromSchool`,`ToStudentId`,`Dated`,`PaymentMethodId`,`SubTotal`,`Discount`,`PaymentStatus`,`DueAmount`,`Total`,`FeesHead`,`AddedBy`,`DateAdded`) VALUES
(1,'Junction School, Karachi',1,'2026-10-01',1,5000,0,'Paid',0,5000,'Monthly Tuition',1,NOW()),
(2,'Junction School, Karachi',2,'2026-10-01',NULL,5000,500,'Unpaid',4500,4500,'Monthly Tuition',1,NOW()),
(3,'Junction School, Karachi',3,'2026-10-01',1,5500,0,'Partial',2500,5500,'Monthly Tuition',1,NOW())
ON DUPLICATE KEY UPDATE `FromSchool`=VALUES(`FromSchool`),`Total`=VALUES(`Total`),`PaymentStatus`=VALUES(`PaymentStatus`),`DueAmount`=VALUES(`DueAmount`);
INSERT INTO `Income` (`Id`,`IncomeHeadId`,`PaymentMethodId`,`Amount`,`Dated`,`RunningYearId`,`Note`) VALUES
(1,2,1,5000,'2026-10-01',1,'Tuition fee receipt JS-2026-001')
ON DUPLICATE KEY UPDATE `Amount`=VALUES(`Amount`),`Note`=VALUES(`Note`);
INSERT INTO `Expense` (`Id`,`ExpenseHeadId`,`PaymentMethodId`,`Amount`,`Dated`,`RunningYearId`,`Note`) VALUES
(1,5,1,2500,'2026-10-03',1,'Stationery for classrooms')
ON DUPLICATE KEY UPDATE `Amount`=VALUES(`Amount`),`Note`=VALUES(`Note`);
INSERT INTO `SalaryPayment` (`Id`,`SalaryGradeId`,`BasicSalary`,`HouseRent`,`TransportAllowance`,`MedicalAllowance`,`OverTimeHourlyRate`,`ProvidentFund`,`HourlyRate`,`TotalAllowance`,`TotalDeduction`,`GrossSalary`,`NetSalary`,`OverTimeTotalHour`,`Bonus`,`Penalty`,`WhichMonth`,`PaymentMethodId`,`ExpenseId`,`Note`,`AddedBy`,`DateAdded`) VALUES
(1,1,45000,9000,3000,2000,250,0,300,14000,0,59000,59000,0,0,0,'2026-10-01',1,4,'Demo October salary',1,NOW())
ON DUPLICATE KEY UPDATE `BasicSalary`=VALUES(`BasicSalary`),`NetSalary`=VALUES(`NetSalary`),`Note`=VALUES(`Note`);

-- Library, transport and hostel
INSERT INTO `LibraryBook` (`Id`,`BookTitle`,`BookId`,`ISBNNo`,`Edition`,`Author`,`Language`,`Price`,`Quantity`,`AlmiraNo`,`CoverPicture`,`AddedBy`,`DateAdded`) VALUES
(1,'English Grammar Grade 5','LIB-001','9780000000001','3rd','Oxford Editors','English','1200',10,'A-01',NULL,5,NOW()),
(2,'Basic Mathematics','LIB-002','9780000000002','2nd','School Board','English','950',8,'A-02',NULL,5,NOW()),
(3,'General Science','LIB-003','9780000000003','1st','School Board','English','1100',6,'A-03',NULL,5,NOW())
ON DUPLICATE KEY UPDATE `BookTitle`=VALUES(`BookTitle`),`Quantity`=VALUES(`Quantity`);
INSERT INTO `LibraryMember` (`Id`,`LibraryId`,`UserId`,`StudentId`,`AddedBy`,`DateAdded`) VALUES
(1,'JS-2026-001',NULL,1,5,NOW()),(2,'JS-2026-002',NULL,2,5,NOW()),(3,'EMP-003',3,NULL,5,NOW())
ON DUPLICATE KEY UPDATE `LibraryId`=VALUES(`LibraryId`),`StudentId`=VALUES(`StudentId`);
INSERT INTO `LibraryIssueAndReturn` (`Id`,`LibraryBookId`,`LibraryMemberId`,`IssueDate`,`DueDate`,`ReturnDate`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,'2026-10-20','2026-11-03',NULL,5,NOW())
ON DUPLICATE KEY UPDATE `LibraryBookId`=VALUES(`LibraryBookId`),`DueDate`=VALUES(`DueDate`);
INSERT INTO `TransportVehicle` (`Id`,`VehicleNumber`,`VehicleModel`,`Driver`,`VehicleLicense`,`VehicleContact`,`Note`) VALUES
(1,'JSC-001','Toyota Hiace','Rashid Khan','DL-DEM0-001','03009990001','Demo school van')
ON DUPLICATE KEY UPDATE `VehicleNumber`=VALUES(`VehicleNumber`),`Driver`=VALUES(`Driver`);
INSERT INTO `TransportRoute` (`Id`,`TransportRouteTitle`,`RouteStart`,`RouteEnd`,`RouteFare`,`AssignVehicle`) VALUES
(1,'Gulshan Route','Gulshan-e-Iqbal','Junction School',2500,'JSC-001')
ON DUPLICATE KEY UPDATE `TransportRouteTitle`=VALUES(`TransportRouteTitle`),`RouteFare`=VALUES(`RouteFare`);
INSERT INTO `TransportMember` (`Id`,`TransportRouteId`,`UserId`,`StudentId`,`AddedBy`,`DateAdded`) VALUES
(1,1,NULL,1,1,NOW()),(2,1,NULL,2,1,NOW())
ON DUPLICATE KEY UPDATE `TransportRouteId`=VALUES(`TransportRouteId`),`StudentId`=VALUES(`StudentId`);
INSERT INTO `Hostel` (`Id`,`HostelName`,`HostelTypeId`,`Address`,`ContactNumber`,`Note`) VALUES
(1,'Junction Boys Residence',1,'Demo campus annex, Karachi','03007770001','Sample hostel')
ON DUPLICATE KEY UPDATE `HostelName`=VALUES(`HostelName`);
INSERT INTO `HostelRoom` (`Id`,`HostalId`,`RoomNo`,`IsAC`,`TotalSeat`,`PricePerSeat`,`AddedBy`,`DateAdded`) VALUES
(1,1,'B-101',0,4,8000,1,NOW())
ON DUPLICATE KEY UPDATE `RoomNo`=VALUES(`RoomNo`),`TotalSeat`=VALUES(`TotalSeat`);
INSERT INTO `HostelMember` (`Id`,`HostelRoomId`,`UserId`,`StudentId`,`AddedBy`,`DateAdded`) VALUES
(1,1,NULL,3,1,NOW())
ON DUPLICATE KEY UPDATE `HostelRoomId`=VALUES(`HostelRoomId`),`StudentId`=VALUES(`StudentId`);

-- Syllabus and student promotion (demo history)
INSERT INTO `Syllabus` (`Id`,`Title`,`ClassId`,`SubjectId`,`SyllabusFile`,`ExtraNote`,`RunningYearId`,`AddedBy`,`DateAdded`) VALUES
(1,'Class 5 English Syllabus',1,1,NULL,'Chapters 1-8, grammar and writing',1,3,NOW()),
(2,'Class 5 Mathematics Syllabus',1,2,NULL,'Fractions, decimals, geometry',1,3,NOW())
ON DUPLICATE KEY UPDATE `Title`=VALUES(`Title`),`ExtraNote`=VALUES(`ExtraNote`);
INSERT INTO `Promotion` (`Id`,`StudentId`,`RunningSessionId`,`PromoteToSessionId`,`CurrentClassId`,`PromoteToClassId`,`PromoteToSectionId`,`ExamMarkId`,`NextRollNumber`,`AddedBy`,`DateAdded`) VALUES
(1,1,1,2,1,2,3,1,'6-A-001',1,NOW())
ON DUPLICATE KEY UPDATE `NextRollNumber`=VALUES(`NextRollNumber`),`PromoteToClassId`=VALUES(`PromoteToClassId`);

-- School communication, notices, events, visitor and calendar
INSERT INTO `Notice` (`Id`,`Title`,`PublishDate`,`NoticeForRoleId`,`Details`,`AddedBy`,`DateAdded`) VALUES
(1,'Welcome to Junction School','2026-10-01',4,'Welcome students. Please check the timetable and assignment section regularly.',1,NOW()),
(2,'Staff Meeting','2026-10-02',5,'Monthly staff meeting in the conference room.',1,NOW()),
(3,'Fee Reminder','2026-10-03',3,'Please check your child fee invoice and contact accounts for assistance.',1,NOW())
ON DUPLICATE KEY UPDATE `Title`=VALUES(`Title`),`Details`=VALUES(`Details`);
INSERT INTO `Event` (`Id`,`EventTitle`,`EventForRoleId`,`EventPlace`,`FromDate`,`ToDate`,`EventImage`,`Details`,`AddedBy`,`DateAdded`) VALUES
(1,'Science Exhibition',4,'School Auditorium','2026-11-20 09:00:00','2026-11-20 14:00:00',NULL,'Student science projects and demonstrations.',1,NOW())
ON DUPLICATE KEY UPDATE `EventTitle`=VALUES(`EventTitle`),`Details`=VALUES(`Details`);
INSERT INTO `News` (`Id`,`Title`,`PublishDate`,`NewsImage`,`NewsText`,`AddedBy`,`DateAdded`) VALUES
(1,'Junction School Demo Portal Launched','2026-10-01',NULL,'The local demonstration portal is ready for testing school administration, classes, fees, attendance, exams and library workflows.',1,NOW())
ON DUPLICATE KEY UPDATE `Title`=VALUES(`Title`),`NewsText`=VALUES(`NewsText`);
INSERT INTO `Holiday` (`Id`,`Title`,`FromDate`,`ToDate`,`Note`,`AddedBy`,`DateAdded`) VALUES
(1,'Demo Mid-Term Break','2026-11-15','2026-11-17','Sample calendar entry',1,NOW())
ON DUPLICATE KEY UPDATE `Title`=VALUES(`Title`),`FromDate`=VALUES(`FromDate`),`ToDate`=VALUES(`ToDate`);
INSERT INTO `Visitor` (`Id`,`Name`,`Phone`,`ComingFrom`,`MeetTo`,`ReasonToMeet`,`Remarks`,`OnDate`,`AddedBy`,`DateAdded`) VALUES
(1,'Imran Qureshi','03005551234','Parent','School Admin','Admission enquiry','Follow up next week','2026-10-26 10:30:00',6,NOW())
ON DUPLICATE KEY UPDATE `Name`=VALUES(`Name`),`ReasonToMeet`=VALUES(`ReasonToMeet`);
INSERT INTO `CertificateType` (`Id`,`CertificateName`,`SchoolName`,`CertificateText`,`FooterLeftText`,`FooterMiddleText`,`FooterRightText`,`Background`,`DateCreated`) VALUES
(1,'Student Character Certificate','Junction School','This is to certify that the student has been enrolled at Junction School.','Principal','Junction School','Date',NULL,NOW())
ON DUPLICATE KEY UPDATE `CertificateName`=VALUES(`CertificateName`),`SchoolName`=VALUES(`SchoolName`);

-- Settings, messages, notifications and document metadata
INSERT INTO `Setting` (`Id`,`SettingKey`,`SettingValue`,`SettingGroup`) VALUES
(1,'DemoMode','true','General'),(2,'SchoolDisplayName','Junction School','School'),(3,'DefaultCurrency','Rs.','Finance')
ON DUPLICATE KEY UPDATE `SettingValue`=VALUES(`SettingValue`),`SettingGroup`=VALUES(`SettingGroup`);
INSERT INTO `Notification` (`Id`,`TableName`,`TableId`,`Details`,`ProcessToUrl`,`IsRead`,`AddedBy`,`DateAdded`,`ToUserId`,`ToRoleId`) VALUES
(1,'Invoice',2,'Demo fee invoice is awaiting payment.','/Invoice',0,1,NOW(),NULL,6),
(2,'Assignment',1,'New English assignment has been added.','/Assignment',0,3,NOW(),NULL,4)
ON DUPLICATE KEY UPDATE `Details`=VALUES(`Details`),`IsRead`=VALUES(`IsRead`);
INSERT INTO `MyDocument` (`Id`,`UserId`,`StudentId`,`Title`,`FileName`,`FileExtension`,`FileSize`,`AddedBy`,`DateAdded`) VALUES
(1,3,NULL,'Teacher Demo Profile Document','teacher-demo.txt','.txt',1,1,NOW()),
(2,NULL,1,'Student Demo Document','student-demo.txt','.txt',1,1,NOW())
ON DUPLICATE KEY UPDATE `Title`=VALUES(`Title`),`FileName`=VALUES(`FileName`);

-- Email tables: sender and recipient IDs point at seeded staff accounts.
INSERT INTO `EmailMessage` (`Id`,`FromUserId`,`Subject`,`MailText`,`DateSend`,`IsForStudent`,`IsApproved`,`ApprovedBy`,`ApprovedDate`) VALUES
(1,1,'Welcome to Junction School','This is a sample internal message for demo testing.',NOW(),0,1,1,NOW())
ON DUPLICATE KEY UPDATE `Subject`=VALUES(`Subject`),`MailText`=VALUES(`MailText`);
INSERT INTO `EmailMember` (`Id`,`EmailMessageId`,`ToUserId`,`IsRead`,`DateUpdated`) VALUES
(1,1,2,0,NOW()),(2,1,3,0,NOW())
ON DUPLICATE KEY UPDATE `EmailMessageId`=VALUES(`EmailMessageId`),`ToUserId`=VALUES(`ToUserId`);
INSERT INTO `EmailAttachment` (`Id`,`EmailMessageId`,`FileUrl`,`IsDeleted`) VALUES
(1,1,'/Content/demo/welcome.txt',0)
ON DUPLICATE KEY UPDATE `FileUrl`=VALUES(`FileUrl`),`IsDeleted`=0;

-- Menus seeded in 02-seed-local.sql. Ensure Super Admin keeps full CRUD on them.
INSERT INTO `MenuPermission` (`MenuId`,`RoleId`,`UserId`,`SortOrder`,`IsCreate`,`IsRead`,`IsUpdate`,`IsDelete`)
SELECT m.`Id`,1,NULL,m.`SortOrder`,1,1,1,1 FROM `Menu` m
WHERE m.`Id` IN (1,2,3,4,5)
AND NOT EXISTS (SELECT 1 FROM `MenuPermission` p WHERE p.`MenuId`=m.`Id` AND p.`RoleId`=1 AND p.`UserId` IS NULL);

COMMIT;

-- Quick verification: expected demo data counts and school identity.
SELECT 'School' AS CheckName, `SchoolName` AS CheckValue FROM `AppSetting` WHERE `Id`=1;
SELECT 'Roles' AS CheckName, COUNT(*) AS CheckValue FROM `Role`;
SELECT 'Staff accounts' AS CheckName, COUNT(*) AS CheckValue FROM `User`;
SELECT 'Students' AS CheckName, COUNT(*) AS CheckValue FROM `Student`;
SELECT 'Guardians' AS CheckName, COUNT(*) AS CheckValue FROM `Guardian`;
SELECT 'Classes' AS CheckName, COUNT(*) AS CheckValue FROM `Classes`;
SELECT 'Subjects' AS CheckName, COUNT(*) AS CheckValue FROM `Subject`;
SELECT 'Invoices' AS CheckName, COUNT(*) AS CheckValue FROM `Invoice`;
