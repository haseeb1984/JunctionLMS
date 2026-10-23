using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ClassRoutineMap : EntityTypeConfiguration<ClassRoutine> 
    {
        public ClassRoutineMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.ClassRoutine_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(true);
             HasRequired(c => c.Section_SectionId).WithMany(o => o.ClassRoutine_SectionIds).HasForeignKey(o => o.SectionId).WillCascadeOnDelete(false);
             HasRequired(c => c.Subject_SubjectId).WithMany(o => o.ClassRoutine_SubjectIds).HasForeignKey(o => o.SubjectId).WillCascadeOnDelete(false);
             HasRequired(c => c.User_TeacherId).WithMany(o => o.ClassRoutine_TeacherIds).HasForeignKey(o => o.TeacherId).WillCascadeOnDelete(false);
             HasRequired(c => c.MDay_DayId).WithMany(o => o.ClassRoutine_DayIds).HasForeignKey(o => o.DayId).WillCascadeOnDelete(false);
             Property(o => o.RoomNumber).HasMaxLength(50);
             ToTable("ClassRoutine");
 

        }
    }
}
