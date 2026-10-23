using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamAttendanceMap : EntityTypeConfiguration<ExamAttendance> 
    {
        public ExamAttendanceMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Student_StudentId).WithMany(o => o.ExamAttendance_StudentIds).HasForeignKey(o => o.StudentId).WillCascadeOnDelete(false);
             HasRequired(c => c.ExamTerm_ExamTermId).WithMany(o => o.ExamAttendance_ExamTermIds).HasForeignKey(o => o.ExamTermId).WillCascadeOnDelete(true);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.ExamAttendance_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             ToTable("ExamAttendance");
 

        }
    }
}
