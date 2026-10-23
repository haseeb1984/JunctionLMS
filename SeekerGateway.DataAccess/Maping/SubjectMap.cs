using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SubjectMap : EntityTypeConfiguration<Subject> 
    {
        public SubjectMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.SubjectName).HasMaxLength(100);
             Property(o => o.SubjectCode).HasMaxLength(50);
             Property(o => o.AuthorName).HasMaxLength(100);
             HasRequired(c => c.SubjectType_SubjectTypeId).WithMany(o => o.Subject_SubjectTypeIds).HasForeignKey(o => o.SubjectTypeId).WillCascadeOnDelete(false);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.Subject_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(true);
             HasRequired(c => c.User_TeacherId).WithMany(o => o.Subject_TeacherIds).HasForeignKey(o => o.TeacherId).WillCascadeOnDelete(false);
             Property(o => o.PassMark).HasMaxLength(50);
             Property(o => o.FullMark).HasMaxLength(50);
             Property(o => o.Note).HasMaxLength(200);
             ToTable("Subject");
 

        }
    }
}
