using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ClassesMap : EntityTypeConfiguration<Classes> 
    {
        public ClassesMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.ClassName).HasMaxLength(100);
             Property(o => o.AliasName).HasMaxLength(100);
             HasRequired(c => c.User_TeacherId).WithMany(o => o.Classes_TeacherIds).HasForeignKey(o => o.TeacherId).WillCascadeOnDelete(false);
             Property(o => o.Note).HasMaxLength(500);
             ToTable("Classes");
 

        }
    }
}
