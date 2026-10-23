using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SectionMap : EntityTypeConfiguration<Section> 
    {
        public SectionMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.Section_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(true);
             Property(o => o.SectionName).HasMaxLength(50);
             HasRequired(c => c.User_TeacherId).WithMany(o => o.Section_TeacherIds).HasForeignKey(o => o.TeacherId).WillCascadeOnDelete(false);
             Property(o => o.Note).HasMaxLength(500);
             ToTable("Section");
 

        }
    }
}
