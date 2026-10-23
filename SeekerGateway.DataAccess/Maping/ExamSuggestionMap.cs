using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamSuggestionMap : EntityTypeConfiguration<ExamSuggestion> 
    {
        public ExamSuggestionMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.SuggestionTitle).HasMaxLength(100);
             HasRequired(c => c.ExamTerm_ExamTermId).WithMany(o => o.ExamSuggestion_ExamTermIds).HasForeignKey(o => o.ExamTermId).WillCascadeOnDelete(true);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.ExamSuggestion_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.ExamSuggestion_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             Property(o => o.Suggestion).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(500);
             ToTable("ExamSuggestion");
 

        }
    }
}
