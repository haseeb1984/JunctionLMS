using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class GuardianMap : EntityTypeConfiguration<Guardian> 
    {
        public GuardianMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.FullName).HasMaxLength(100);
             HasRequired(c => c.GuardianRelation_GuardianRelationId).WithMany(o => o.Guardian_GuardianRelationIds).HasForeignKey(o => o.GuardianRelationId).WillCascadeOnDelete(false);
             Property(o => o.PhoneNumber).HasMaxLength(15);
             Property(o => o.Profession).HasMaxLength(100);
             Property(o => o.Address1).HasMaxLength(200);
             Property(o => o.Address2).HasMaxLength(200);
             Property(o => o.Religion).HasMaxLength(100);
             HasRequired(c => c.Role_RoleId).WithMany(o => o.Guardian_RoleIds).HasForeignKey(o => o.RoleId).WillCascadeOnDelete(false);
             Property(o => o.Email).HasMaxLength(50);
             Property(o => o.Password).HasMaxLength(100);
             Property(o => o.ProfilePicture).HasMaxLength(100);
             Property(o => o.About).HasMaxLength(500);
             ToTable("Guardian");
 

        }
    }
}
