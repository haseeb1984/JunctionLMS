using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class AssignmentMap : EntityTypeConfiguration<Assignment> 
    {
        public AssignmentMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.AssignmentTitle).HasMaxLength(100);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.Assignment_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(true);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.Assignment_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             Property(o => o.AssignmentFile).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(500);
             HasRequired(c => c.SessionYear_RunningYearId).WithMany(o => o.Assignment_RunningYearIds).HasForeignKey(o => o.RunningYearId).WillCascadeOnDelete(false);
             ToTable("Assignment");
 

        }
    }
}
