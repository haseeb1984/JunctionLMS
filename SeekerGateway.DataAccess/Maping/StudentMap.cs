using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class StudentMap : EntityTypeConfiguration<Student> 
    {
        public StudentMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.FullName).HasMaxLength(100);
             HasRequired(c => c.Guardian_GuardianId).WithMany(o => o.Student_GuardianIds).HasForeignKey(o => o.GuardianId).WillCascadeOnDelete(false);
             Property(o => o.PhoneNumber).HasMaxLength(15);
             Property(o => o.Address1).HasMaxLength(200);
             Property(o => o.Address2).HasMaxLength(200);
             Property(o => o.Religion).HasMaxLength(100);
             HasRequired(c => c.Role_RoleId).WithMany(o => o.Student_RoleIds).HasForeignKey(o => o.RoleId).WillCascadeOnDelete(false);
             Property(o => o.Email).HasMaxLength(50);
             Property(o => o.Password).HasMaxLength(100);
             Property(o => o.ProfilePicture).HasMaxLength(100);
             HasRequired(c => c.Gender_GenderId).WithMany(o => o.Student_GenderIds).HasForeignKey(o => o.GenderId).WillCascadeOnDelete(false);
             Property(o => o.BloodGroup).HasMaxLength(20);
             HasRequired(c => c.Classes_ClassId).WithMany(o => o.Student_ClassIds).HasForeignKey(o => o.ClassId).WillCascadeOnDelete(false);
             HasRequired(c => c.Section_SectionId).WithMany(o => o.Student_SectionIds).HasForeignKey(o => o.SectionId).WillCascadeOnDelete(false);
             Property(o => o.RollNumber).HasMaxLength(100);
             Property(o => o.RegistrationNo).HasMaxLength(100);
             Property(o => o.About).HasMaxLength(500);
             ToTable("Student");
 

        }
    }
}
