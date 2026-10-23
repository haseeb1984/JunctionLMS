using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class PromotionMap : EntityTypeConfiguration<Promotion> 
    {
        public PromotionMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Student_StudentId).WithMany(o => o.Promotion_StudentIds).HasForeignKey(o => o.StudentId).WillCascadeOnDelete(false);
             HasRequired(c => c.SessionYear_RunningSessionId).WithMany(o => o.Promotion_RunningSessionIds).HasForeignKey(o => o.RunningSessionId).WillCascadeOnDelete(false);
             HasRequired(c => c.SessionYear_PromoteToSessionId).WithMany(o => o.Promotion_PromoteToSessionIds).HasForeignKey(o => o.PromoteToSessionId).WillCascadeOnDelete(false);
             HasRequired(c => c.Classes_CurrentClassId).WithMany(o => o.Promotion_CurrentClassIds).HasForeignKey(o => o.CurrentClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Classes_PromoteToClassId).WithMany(o => o.Promotion_PromoteToClassIds).HasForeignKey(o => o.PromoteToClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Section_PromoteToSectionId).WithMany(o => o.Promotion_PromoteToSectionIds).HasForeignKey(o => o.PromoteToSectionId).WillCascadeOnDelete(false);
             HasRequired(c => c.ExamMark_ExamMarkId).WithMany(o => o.Promotion_ExamMarkIds).HasForeignKey(o => o.ExamMarkId).WillCascadeOnDelete(false);
             Property(o => o.NextRollNumber).HasMaxLength(100);
             ToTable("Promotion");
 

        }
    }
}
