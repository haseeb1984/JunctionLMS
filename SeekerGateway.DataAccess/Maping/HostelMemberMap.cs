using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class HostelMemberMap : EntityTypeConfiguration<HostelMember> 
    {
        public HostelMemberMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.HostelRoom_HostelRoomId).WithMany(o => o.HostelMember_HostelRoomIds).HasForeignKey(o => o.HostelRoomId).WillCascadeOnDelete(true);
             HasOptional(c => c.User_UserId).WithMany(o => o.HostelMember_UserIds).HasForeignKey(o => o.UserId);
             HasOptional(c => c.Student_StudentId).WithMany(o => o.HostelMember_StudentIds).HasForeignKey(o => o.StudentId);
             ToTable("HostelMember");
 

        }
    }
}
