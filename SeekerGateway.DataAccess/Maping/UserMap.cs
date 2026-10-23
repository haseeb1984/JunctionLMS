using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class UserMap : EntityTypeConfiguration<User> 
    {
        public UserMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.UserName).HasMaxLength(100);
             Property(o => o.Password).HasMaxLength(100);
             Property(o => o.FullName).HasMaxLength(100);
             HasRequired(c => c.Designation_DesignationId).WithMany(o => o.User_DesignationIds).HasForeignKey(o => o.DesignationId).WillCascadeOnDelete(false);
             Property(o => o.Phone).HasMaxLength(15);
             Property(o => o.Address1).HasMaxLength(500);
             Property(o => o.Address2).HasMaxLength(500);
             HasRequired(c => c.Gender_GenderId).WithMany(o => o.User_GenderIds).HasForeignKey(o => o.GenderId).WillCascadeOnDelete(false);
             Property(o => o.BloodGroup).HasMaxLength(10);
             Property(o => o.Religion).HasMaxLength(100);
             HasRequired(c => c.Role_RoleId).WithMany(o => o.User_RoleIds).HasForeignKey(o => o.RoleId).WillCascadeOnDelete(false);
             Property(o => o.Email).HasMaxLength(50);
             Property(o => o.ProfilePicture).HasMaxLength(100);
             Property(o => o.Resume).HasMaxLength(100);
             HasRequired(c => c.SalaryGrade_SalaryGradeId).WithMany(o => o.User_SalaryGradeIds).HasForeignKey(o => o.SalaryGradeId).WillCascadeOnDelete(false);
             HasRequired(c => c.SalaryType_SalaryTypeId).WithMany(o => o.User_SalaryTypeIds).HasForeignKey(o => o.SalaryTypeId).WillCascadeOnDelete(false);
             Property(o => o.Facebook).HasMaxLength(100);
             Property(o => o.Linkedin).HasMaxLength(100);
             Property(o => o.Twitter).HasMaxLength(100);
             Property(o => o.Pinterest).HasMaxLength(100);
             Property(o => o.Youtube).HasMaxLength(100);
             Property(o => o.Instagram).HasMaxLength(100);
             Property(o => o.GooglePlus).HasMaxLength(100);
             Property(o => o.AboutUs).HasMaxLength(500);
             ToTable("User");
 

        }
    }
}
