using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Models
{
    public class SIContext : DbContext
    {
        public SIContext()
            : base("name=SIConnectionString")
        {
        }

         
		public virtual DbSet<Role> Roles { get; set; }
		public virtual DbSet<User> Users { get; set; }
		public virtual DbSet<RoleUser> RoleUsers { get; set; }
		public virtual DbSet<Menu> Menus { get; set; }
		public virtual DbSet<MenuPermission> MenuPermissions { get; set; }
		public virtual DbSet<AppSetting> AppSettings { get; set; }
		public virtual DbSet<Language> Languages { get; set; }
		public virtual DbSet<SessionYear> SessionYears { get; set; }
		public virtual DbSet<Setting> Settings { get; set; }
		public virtual DbSet<Designation> Designations { get; set; }
		public virtual DbSet<Gender> Genders { get; set; }
		public virtual DbSet<SalaryGrade> SalaryGrades { get; set; }
		public virtual DbSet<SalaryType> SalaryTypes { get; set; }
		public virtual DbSet<Classes> Classess { get; set; }
		public virtual DbSet<Section> Sections { get; set; }
		public virtual DbSet<Subject> Subjects { get; set; }
		public virtual DbSet<SubjectType> SubjectTypes { get; set; }
		public virtual DbSet<Syllabus> Syllabuss { get; set; }
		public virtual DbSet<ClassRoutine> ClassRoutines { get; set; }
		public virtual DbSet<MDay> MDays { get; set; }
		public virtual DbSet<Guardian> Guardians { get; set; }
		public virtual DbSet<GuardianRelation> GuardianRelations { get; set; }
		public virtual DbSet<Student> Students { get; set; }
		public virtual DbSet<UserAttendance> UserAttendances { get; set; }
		public virtual DbSet<StudentAttendance> StudentAttendances { get; set; }
		public virtual DbSet<Assignment> Assignments { get; set; }
		public virtual DbSet<ExamGrade> ExamGrades { get; set; }
		public virtual DbSet<ExamTerm> ExamTerms { get; set; }
		public virtual DbSet<ExamSchedule> ExamSchedules { get; set; }
		public virtual DbSet<ExamSuggestion> ExamSuggestions { get; set; }
		public virtual DbSet<ExamAttendance> ExamAttendances { get; set; }
		public virtual DbSet<ExamMark> ExamMarks { get; set; }
		public virtual DbSet<Promotion> Promotions { get; set; }
		public virtual DbSet<CertificateType> CertificateTypes { get; set; }
		public virtual DbSet<LibraryBook> LibraryBooks { get; set; }
		public virtual DbSet<LibraryMember> LibraryMembers { get; set; }
		public virtual DbSet<LibraryIssueAndReturn> LibraryIssueAndReturns { get; set; }
		public virtual DbSet<TransportVehicle> TransportVehicles { get; set; }
		public virtual DbSet<TransportRoute> TransportRoutes { get; set; }
		public virtual DbSet<TransportMember> TransportMembers { get; set; }
		public virtual DbSet<HostelType> HostelTypes { get; set; }
		public virtual DbSet<Hostel> Hostels { get; set; }
		public virtual DbSet<HostelRoom> HostelRooms { get; set; }
		public virtual DbSet<HostelMember> HostelMembers { get; set; }
		public virtual DbSet<Notice> Notices { get; set; }
		public virtual DbSet<News> Newss { get; set; }
		public virtual DbSet<Holiday> Holidays { get; set; }
		public virtual DbSet<Event> Events { get; set; }
		public virtual DbSet<Visitor> Visitors { get; set; }
		public virtual DbSet<SalaryPayment> SalaryPayments { get; set; }
		public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }
		public virtual DbSet<LedgerHead> LedgerHeads { get; set; }
		public virtual DbSet<Income> Incomes { get; set; }
		public virtual DbSet<Expense> Expenses { get; set; }
		public virtual DbSet<MyDocument> MyDocuments { get; set; }
		public virtual DbSet<FeesHead> FeesHeads { get; set; }
		public virtual DbSet<Invoice> Invoices { get; set; }
		public virtual DbSet<Notification> Notifications { get; set; }
		public virtual DbSet<EmailAttachment> EmailAttachments { get; set; }
		public virtual DbSet<EmailMember> EmailMembers { get; set; }
		public virtual DbSet<EmailMessage> EmailMessages { get; set; }

        

        //
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
          

            modelBuilder.Configurations.Add(new SeekerGateway.Maping.RoleMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.UserMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.RoleUserMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.MenuMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.MenuPermissionMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.AppSettingMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.LanguageMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SessionYearMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SettingMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.DesignationMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.GenderMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SalaryGradeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SalaryTypeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ClassesMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SectionMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SubjectMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SubjectTypeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SyllabusMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ClassRoutineMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.MDayMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.GuardianMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.GuardianRelationMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.StudentMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.UserAttendanceMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.StudentAttendanceMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.AssignmentMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamGradeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamTermMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamScheduleMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamSuggestionMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamAttendanceMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExamMarkMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.PromotionMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.CertificateTypeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.LibraryBookMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.LibraryMemberMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.LibraryIssueAndReturnMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.TransportVehicleMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.TransportRouteMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.TransportMemberMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.HostelTypeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.HostelMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.HostelRoomMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.HostelMemberMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.NoticeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.NewsMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.HolidayMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.EventMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.VisitorMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.SalaryPaymentMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.PaymentMethodMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.LedgerHeadMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.IncomeMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.ExpenseMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.MyDocumentMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.FeesHeadMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.InvoiceMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.NotificationMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.EmailAttachmentMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.EmailMemberMap());
			modelBuilder.Configurations.Add(new SeekerGateway.Maping.EmailMessageMap());


            base.OnModelCreating(modelBuilder);
        }
        //
    }
}
 
