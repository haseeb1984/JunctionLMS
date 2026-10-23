using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class TransportMemberMap : EntityTypeConfiguration<TransportMember> 
    {
        public TransportMemberMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.TransportRoute_TransportRouteId).WithMany(o => o.TransportMember_TransportRouteIds).HasForeignKey(o => o.TransportRouteId).WillCascadeOnDelete(true);
             HasOptional(c => c.User_UserId).WithMany(o => o.TransportMember_UserIds).HasForeignKey(o => o.UserId);
             HasOptional(c => c.Student_StudentId).WithMany(o => o.TransportMember_StudentIds).HasForeignKey(o => o.StudentId);
             ToTable("TransportMember");
 

        }
    }
}
