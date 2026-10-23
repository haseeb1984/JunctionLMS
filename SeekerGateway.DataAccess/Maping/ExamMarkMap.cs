using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamMarkMap : EntityTypeConfiguration<ExamMark> 
    {
        public ExamMarkMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Student_StudentId).WithMany(o => o.ExamMark_StudentIds).HasForeignKey(o => o.StudentId).WillCascadeOnDelete(false);
             HasRequired(c => c.ExamTerm_ExamTermId).WithMany(o => o.ExamMark_ExamTermIds).HasForeignKey(o => o.ExamTermId).WillCascadeOnDelete(true);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.ExamMark_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.ExamMark_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             HasRequired(c => c.Section_SectionId).WithMany(o => o.ExamMark_SectionIds).HasForeignKey(o => o.SectionId).WillCascadeOnDelete(false);
             HasRequired(c => c.ExamGrade_ExamGradeId).WithMany(o => o.ExamMark_ExamGradeIds).HasForeignKey(o => o.ExamGradeId).WillCascadeOnDelete(false);
             Property(o => o.Remark).HasMaxLength(100);
             ToTable("ExamMark");
 

        }
    }
}
