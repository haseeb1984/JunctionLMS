using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class EventMap : EntityTypeConfiguration<Event> 
    {
        public EventMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.EventTitle).HasMaxLength(100);
             HasRequired(c => c.Role_EventForRoleId).WithMany(o => o.Event_EventForRoleIds).HasForeignKey(o => o.EventForRoleId).WillCascadeOnDelete(false);
             Property(o => o.EventPlace).HasMaxLength(100);
             Property(o => o.EventImage).HasMaxLength(100);
             Property(o => o.Details).HasMaxLength(1000);
             ToTable("Event");
 

        }
    }
}
