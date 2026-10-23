using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamTermMap : EntityTypeConfiguration<ExamTerm> 
    {
        public ExamTermMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.ExamTitle).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(200);
             HasRequired(c => c.SessionYear_RunningYearId).WithMany(o => o.ExamTerm_RunningYearIds).HasForeignKey(o => o.RunningYearId).WillCascadeOnDelete(false);
             ToTable("ExamTerm");
 

        }
    }
}
