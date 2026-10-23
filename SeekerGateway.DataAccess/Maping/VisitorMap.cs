using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class VisitorMap : EntityTypeConfiguration<Visitor> 
    {
        public VisitorMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Name).HasMaxLength(100);
             Property(o => o.Phone).HasMaxLength(15);
             Property(o => o.ComingFrom).HasMaxLength(150);
             Property(o => o.MeetTo).HasMaxLength(100);
             Property(o => o.ReasonToMeet).HasMaxLength(200);
             Property(o => o.Remarks).HasMaxLength(200);
             ToTable("Visitor");
 

        }
    }
}
