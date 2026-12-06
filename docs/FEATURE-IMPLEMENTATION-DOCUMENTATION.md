# JunctionLMS — Complete Learning & School Management Feature Catalogue

> **Portfolio source of truth**  
> Product: **JunctionLMS / SeekerGateway — School, College & Learning Institution Management System**  
> Repository: `haseeb1984/JunctionLMS` · Documentation snapshot: 6 December 2026  
> This catalogue brings together the legacy SeekerGateway education-management domain and the wider JunctionLMS product vision. It is intended for portfolio product pages and case studies.

## 1. Product overview and positioning

JunctionLMS is a comprehensive education and institution management platform designed to organize academic administration, student records, teaching workflows, examinations, attendance, fees, finance, HR, library, transport, hostel and school communications in one system.

The platform supports the day-to-day administrative and academic lifecycle of schools and educational institutions: configure academic years and classes, enroll students, manage guardians, organize subjects and timetables, record attendance, conduct examinations, manage fees and invoices, coordinate staff and payroll, and maintain student-support services such as library, transport and hostel.

**Target users**
- Schools and colleges.
- Private education networks and multi-campus institutions.
- School administrators and principals.
- Teachers and academic coordinators.
- Students and parents/guardians.
- Finance, HR, library, transport and hostel teams.

**Core value proposition**
- Centralize academic and administrative records.
- Connect students, guardians, classes, sections and academic sessions.
- Organize curriculum, assignments, timetables and examinations.
- Track student and staff attendance.
- Manage fees, invoices, payments and institution finances.
- Coordinate employee records and salary administration.
- Support library circulation, transport routes and hostel operations.
- Publish notices, news, events, documents and notifications.
- Configure role-based access and menu permissions.

## 2. Platform structure and user roles

The SeekerGateway solution is organized into ASP.NET MVC web application, domain models, repository/data-access and Entity Framework persistence layers.

### User roles and actors

| Role | Product responsibilities |
|---|---|
| Institution administrator / principal | Configure academic sessions, classes, sections, subjects, staff, users, permissions, settings and institution-wide operations. |
| Academic coordinator | Organize curriculum, class routines, assignments, examinations, marks, grades and academic records. |
| Teacher | Work with assigned classes/subjects, assignments, attendance and examination-related records. |
| Student | Access personal academic information, attendance, assignments, notices and institution communications according to configured access. |
| Parent / guardian | Maintain student/guardian relationships and follow student-related academic and institutional information. |
| Finance officer / cashier | Manage fee heads, invoices, payment methods, income, expenses and financial records. |
| HR / payroll officer | Manage employee designations, attendance, salary grades, salary types and salary payments. |
| Librarian | Maintain books, library members and issue/return records. |
| Transport coordinator | Manage vehicles, routes and student transport membership. |
| Hostel administrator | Manage hostel types, hostels, rooms and resident membership. |
| Office / communications staff | Maintain events, holidays, notices, news, email communications, attachments and documents. |

## 3. Institution setup and administration

### Academic and institution configuration
- Academic session/year management.
- Class management.
- Section management.
- Subject and subject-type configuration.
- Gender and language reference data.
- Designation and staff classification.
- Payment method configuration.
- System settings and application settings.
- Menu and navigation management.
- Role and role-user assignments.
- Menu permission configuration.

### User administration
- User records.
- User role assignment.
- Employee/staff records.
- User attendance.
- User-related documents.
- Profile and institutional information.
- Role-based navigation and access configuration.

## 4. Student and guardian management

### Student records
- Student profile and personal information.
- Student registration and record management.
- Class and section association.
- Academic session association.
- Gender and reference information.
- Student documents.
- Student attendance records.
- Student-related notifications and communication.

### Guardian management
- Guardian records.
- Guardian/student relationship.
- Guardian relationship types.
- Multiple guardian relationship support through guardian and relation entities.
- Student and guardian information management.

### Student administration journey
1. Configure academic session, class and section.
2. Register student information.
3. Associate guardian and relationship details.
4. Assign student to the relevant class/section and academic session.
5. Maintain student attendance and academic records.
6. Use the student's academic, finance and communication records throughout the session.

## 5. Academic structure and curriculum

### Classes and sections
- Class records.
- Section records.
- Academic session association.
- Class/section organization.
- Student placement and academic grouping.

### Subjects and curriculum
- Subject catalogue.
- Subject type classification.
- Subject association with academic structure.
- Syllabus records.
- Syllabus maintenance.
- Curriculum organization by academic session/class/subject.

### Class routines and timetable
- Class routine records.
- Day-based schedule structure.
- Subject and class routine association.
- Academic timetable organization.

### Assignments
- Assignment records.
- Assignment information and descriptions.
- Academic/class association.
- Assignment administration and record management.

### Student progression
- Promotion records.
- Academic session progression.
- Student promotion and next-session administration.

## 6. Attendance management

### Student attendance
- Student attendance records.
- Attendance association with student and academic context.
- Attendance date and attendance status.
- Student attendance administration and reporting.

### Staff attendance
- User/employee attendance records.
- Attendance association with staff member.
- Staff attendance management for HR and payroll workflows.

## 7. Examination and assessment management

### Examination setup
- Exam term records.
- Exam schedule.
- Exam attendance.
- Exam subject and academic associations.
- Exam suggestions and supporting records.

### Marks and grading
- Exam marks.
- Exam grade records.
- Student examination performance.
- Exam attendance and result association.
- Grade and assessment record management.

### Examination workflow
1. Configure academic session and class/subject structure.
2. Create examination term.
3. Define exam schedule.
4. Record student exam attendance.
5. Enter marks and grade information.
6. Maintain examination suggestions and result records.
7. Use academic records for student progress and institution reporting.

## 8. Fees, invoices and financial management

### Fee configuration
- Fee head catalogue.
- Payment method configuration.
- Fee and invoice records.
- Financial ledger heads.

### Invoices and collections
- Invoice records.
- Invoice/student financial association.
- Payment method reference.
- Invoice management and financial record tracking.

### Institution finance
- Income records.
- Expense records.
- Ledger head classification.
- Financial transaction records.
- Institution income and expense organization.

### Finance workflow
1. Configure fee heads and payment methods.
2. Maintain student fee/invoice records.
3. Record collections and payment information.
4. Record other institution income and expenses.
5. Organize financial records under ledger heads.

## 9. Human resources and payroll

### Employee administration
- User/employee records.
- Designations.
- Staff classification.
- Employee attendance.
- Staff document records.

### Salary structure
- Salary grades.
- Salary types.
- Salary payment records.
- Employee salary associations.
- Payroll record management.

### HR workflow
1. Maintain employee profile and designation.
2. Configure salary grade and salary type.
3. Record employee attendance.
4. Maintain salary payment entries.
5. Keep staff and payroll records organized within institution administration.

## 10. Library management

- Library book catalogue.
- Library member records.
- Library issue records.
- Library return records.
- Book circulation history.
- Member-to-library association.
- Library issue and return administration.

### Library workflow
1. Register books and library members.
2. Issue a book to a member.
3. Maintain issue/return records.
4. Record returned books and circulation history.

## 11. Transport management

- Transport route records.
- Transport vehicle records.
- Vehicle and route organization.
- Student transport membership.
- Route and vehicle association.
- Transport member administration.

### Transport workflow
1. Configure routes.
2. Register transport vehicles.
3. Associate student transport members with route/vehicle arrangements.
4. Maintain transport membership and route information.

## 12. Hostel and residential management

- Hostel type catalogue.
- Hostel records.
- Hostel room records.
- Hostel member records.
- Room and hostel association.
- Student/resident hostel membership.
- Hostel administration and allocation records.

### Hostel workflow
1. Configure hostel types.
2. Register hostels.
3. Create hostel rooms.
4. Associate members with hostel and room records.
5. Maintain hostel occupancy and membership information.

## 13. Communication, events and institution content

### News and notices
- News records.
- Notice records.
- Institution announcements.
- Notice and news administration.

### Events and holidays
- Event records.
- Holiday records.
- Institution event calendar information.
- Holiday and event administration.

### Email communication
- Email member records.
- Email message records.
- Email attachments.
- Communication record management.

### Notifications and documents
- Notification records.
- User notification associations.
- Personal/institution document records.
- Document and attachment management.

## 14. Reports, lists and administrative workspaces

The application includes dedicated management screens for the major academic and administrative entities, including:
- Student and guardian records.
- Classes, sections and subjects.
- Attendance records.
- Assignments and syllabus.
- Exam terms, schedules, attendance, marks and grades.
- Fee heads, invoices, income and expenses.
- Staff, designations, salary grades, salary types and payments.
- Library books, members and issue/return records.
- Transport routes, vehicles and members.
- Hostels, rooms and members.
- Events, holidays, notices, news and notifications.
- Users, roles, menus and permissions.
- Application and system settings.

The interface includes list, create, edit, detail and delete views for the corresponding management areas, together with multi-view listing screens and data-table presentation patterns.

## 15. Data model and application architecture

### Application layers
- ASP.NET MVC web application.
- Entity Framework data-access project.
- Domain model project.
- Repository abstraction.
- Entity Framework context and mapping configuration.
- Relational database persistence.
- MVC controllers, Razor views and application routes.
- Role, menu and permission model.

### Core business entities
Student, Guardian, GuardianRelation, Classes, Section, SessionYear, Subject, SubjectType, Syllabus, ClassRoutine, Assignment, Promotion, StudentAttendance, ExamTerm, ExamSchedule, ExamAttendance, ExamMark, ExamGrade, ExamSuggestion, FeesHead, Invoice, PaymentMethod, Income, Expense, LedgerHead, User, Designation, SalaryGrade, SalaryType, SalaryPayment, UserAttendance, LibraryBook, LibraryMember, LibraryIssueAndReturn, TransportRoute, TransportVehicle, TransportMember, HostelType, Hostel, HostelRoom, HostelMember, Event, Holiday, News, Notice, Notification, EmailMember, EmailMessage, EmailAttachment, MyDocument, Role, RoleUser, Menu, MenuPermission, AppSetting and Setting.

## 16. End-to-end institution journeys

### Student lifecycle
Set up academic session and classes, register student and guardians, assign class/section, maintain attendance and assignments, record examination performance and preserve student academic history.

### Teaching and academic administration
Configure subjects and syllabus, organize class routines, manage assignments, schedule exams, record attendance and marks, and maintain grade information.

### Fee and finance operations
Configure fee heads and payment methods, maintain invoices, record payments, organize income/expenses and classify finance records through ledger heads.

### Staff and payroll operations
Maintain employee and designation information, configure salary grades/types, record attendance and maintain salary payment records.

### Student support services
Maintain library books and circulation, organize transport routes and vehicles, and coordinate hostel rooms and resident memberships.

### Institution communications
Publish news and notices, maintain events and holidays, distribute notifications and manage email messages, attachments and documents.

## 17. Product expansion roadmap

These capabilities represent the wider JunctionLMS product direction and can be included as planned product scope alongside the core school administration modules.

### Modern learning experience
- Dedicated student and parent portals.
- Teacher workspace and class dashboard.
- Online learning resources and lesson delivery.
- Digital assignment submission and grading.
- Online assessments and examination experience.
- Learning progress and performance analytics.

### Communication and engagement
- Parent-teacher communication.
- Automated attendance and fee reminders.
- Student and guardian notification preferences.
- Expanded email/SMS/WhatsApp communication channels.
- Announcements targeted by class, section or role.

### Academic intelligence
- Advanced student performance dashboards.
- Gradebooks and report cards.
- Class/subject performance comparisons.
- Academic progression insights.
- Curriculum and syllabus planning tools.

### Finance and campus operations
- Expanded fee plans and recurring collection workflows.
- Financial reconciliation and institution-level dashboards.
- Advanced HR and payroll reporting.
- Library inventory and overdue reminders.
- Transport route planning and operational tracking.
- Hostel occupancy and allocation insights.

### Modern platform evolution
- Modernized responsive interface.
- Expanded API and integration layer.
- Multi-campus institution management.
- Advanced role and permission administration.
- Data import/export and institution onboarding tools.

## 18. Portfolio-ready product description

**Short description**

JunctionLMS is an education and school management platform that centralizes student records, academic administration, attendance, examinations, fees, finance, HR, library, transport, hostel and institution communications.

**Long description**

JunctionLMS helps educational institutions manage academic and administrative operations through a unified school management environment. Administrators can organize academic sessions, classes, sections, subjects, syllabus and timetables; maintain student and guardian records; manage attendance, assignments and examinations; and coordinate marks and grades. The platform extends beyond academics with fee heads, invoices, payment methods, income and expenses, staff attendance and payroll records, library circulation, transport routes and vehicles, hostel rooms and memberships, plus institution news, notices, events, holidays, email communication and documents. Its role and menu permission model provides a configurable foundation for school administrators, teachers, students, guardians and operational teams.

**Portfolio feature groups**
1. Student & Guardian Management
2. Academic Sessions, Classes & Sections
3. Subjects, Syllabus & Class Timetables
4. Assignments & Student Attendance
5. Examination Scheduling & Assessment
6. Marks, Grades & Academic Records
7. Fees, Invoices & Financial Management
8. HR, Staff Attendance & Payroll
9. Library Management
10. Transport & Route Management
11. Hostel & Residential Management
12. News, Notices, Events & Notifications
13. User Roles, Menus & Permissions
14. Institution Administration & Settings

## 19. Documentation conventions

- Present JunctionLMS as a complete institution-management platform spanning academic and operational departments.
- Include both current domain capabilities and planned product expansion.
- Describe modules as connected parts of one school-management solution.
- Do not invent external integrations, online learning delivery, mobile apps or quantified education outcomes.
- Avoid negative portfolio wording such as “missing”, “incomplete” or “not implemented”.
- Distinguish product capabilities from measured institutional outcomes; publish results only when supported by project evidence.

## 20. Visitor and front-office records

- Visitor directory and listing workspace.
- Visitor profile and detail view.
- Visitor record creation and editing.
- Visitor record deletion workflow.
- Multi-view visitor workspace for working with visitor records alongside the main listing.
- Grid-based visitor data presentation.
- Visitor information maintained as a distinct institution record from enrolled students and guardians.

### Front-office journey
1. Office staff opens the visitor workspace.
2. A visitor record is created with the available visitor information.
3. Staff can review, update and search visitor records through the management views.
4. Visitor information remains available separately from student enrolment records.

## 21. Certificates, student progression and academic records

### Certificate configuration
- Certificate type catalogue.
- Certificate type creation and editing.
- Certificate background image upload.
- Existing certificate background image retention during edits.
- Certificate type detail and listing views.
- Multi-view certificate type management.

### Academic progression
- Student promotion records.
- Promotion administration and history.
- Academic session progression data.
- Promotion records associated with the institution's student/class/session structure.

### Assessment administration
- Examination term and schedule management.
- Examination attendance.
- Student marks and grade records.
- Exam suggestions.
- Grade catalogue administration.
- Certificate type configuration to support institution-issued academic certificates.

## 22. Institution email, attachments and document repository

### Email communication records
- Email member directory.
- Email message records.
- Email message creation, editing and detail views.
- Email member association with message records.
- Email attachment association and related listing.
- Message-to-member and message-to-attachment grid views.

### Email attachments
- Attachment records.
- File upload for email attachments.
- Attachment editing and replacement.
- Attachment detail and listing views.
- Attachment deletion workflow.

### Institution document repository
- Personal/institution document records.
- Document file upload.
- Document metadata management.
- Document details and listing.
- Document editing and replacement.
- Document deletion workflow.
- Multi-view document workspace.

### Documents and communication journey
1. Office staff maintains email member records.
2. Email message records organize institutional communication content.
3. Attachments can be associated with the relevant message.
4. Documents are uploaded and maintained in the document workspace.
5. Staff can retrieve the stored records and files through the corresponding management screens.

## 23. Notification centre and institution communications

- Notification record creation and maintenance.
- Notification detail and listing views.
- User-to-notification association through the notification data model.
- Institution announcements through notices and news.
- Event and holiday information for the institutional calendar.
- Email member, message and attachment records for communication administration.
- Notification and announcement records available through role-aware institution navigation.

## 24. Master data, reference catalogues and configuration

The administration layer includes dedicated reference-data workspaces for:
- Academic session/year.
- Gender.
- Language.
- Guardian relationship type.
- Subject type.
- Exam grade.
- Designation.
- Salary grade.
- Salary type.
- Payment method.
- Day-of-week reference data.
- Certificate type.

These catalogues standardize data used by student enrolment, academic scheduling, examination, HR, payroll, finance and certificate workflows.

## 25. Administrative workspaces and dashboard presentation

- Dedicated dashboard landing page.
- Date-range-driven chart data endpoint.
- Line-chart data for a configurable recent-day window.
- Grid/list workspaces for major institution entities.
- Detail, create and edit screens for managed records.
- Multi-view screens for selected management modules.
- Role, user and menu administration.
- Menu-permission configuration for role-aware navigation.
- Shared application and system settings.
- Dedicated management areas across academic, finance, HR, library, transport, hostel, communications and front-office records.

## 26. Portfolio-ready institution capability map

### Academic administration
- Academic sessions, classes, sections and subjects.
- Curriculum, syllabus and class routines.
- Assignments, student attendance and staff attendance.
- Examination terms, schedules, attendance, marks and grades.
- Student promotion and certificate type management.

### Student and front-office services
- Student and guardian records.
- Guardian relationships.
- Visitor records.
- Student documents and institution file repository.
- Notifications and institution communications.

### Finance and workforce
- Fee heads, invoices, payment methods and ledger heads.
- Income and expense records.
- Employee designations and attendance.
- Salary grades, salary types and salary payment records.

### Campus support services
- Library catalogue, members and issue/return circulation.
- Transport routes, vehicles and student transport members.
- Hostel types, hostels, rooms and resident membership.

### Institution governance
- User and role management.
- Role-to-user assignment.
- Menu and permission administration.
- Academic and operational reference data.
- Dashboard charts and administrative workspaces.

