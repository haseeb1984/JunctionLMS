using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SyllabusMap : EntityTypeConfiguration<Syllabus> 
    {
        public SyllabusMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Title).HasMaxLength(100);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.Syllabus_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(true);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.Syllabus_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             Property(o => o.SyllabusFile).HasMaxLength(100);
             Property(o => o.ExtraNote).HasMaxLength(500);
             HasRequired(c => c.SessionYear_RunningYearId).WithMany(o => o.Syllabus_RunningYearIds).HasForeignKey(o => o.RunningYearId).WillCascadeOnDelete(false);
             ToTable("Syllabus");
 

        }
    }
}
