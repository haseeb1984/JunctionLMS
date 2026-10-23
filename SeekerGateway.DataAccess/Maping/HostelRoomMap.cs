using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class HostelRoomMap : EntityTypeConfiguration<HostelRoom> 
    {
        public HostelRoomMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Hostel_HostalId).WithMany(o => o.HostelRoom_HostalIds).HasForeignKey(o => o.HostalId).WillCascadeOnDelete(false);
             Property(o => o.RoomNo).HasMaxLength(100);
             ToTable("HostelRoom");
 

        }
    }
}
