using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamScheduleMap : EntityTypeConfiguration<ExamSchedule> 
    {
        public ExamScheduleMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.ExamTerm_ExamTermId).WithMany(o => o.ExamSchedule_ExamTermIds).HasForeignKey(o => o.ExamTermId).WillCascadeOnDelete(true);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.ExamSchedule_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.ExamSchedule_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             Property(o => o.RoomNumber).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(200);
             ToTable("ExamSchedule");
 

        }
    }
}
