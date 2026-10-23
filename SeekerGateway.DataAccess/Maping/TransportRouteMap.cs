using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class TransportRouteMap : EntityTypeConfiguration<TransportRoute> 
    {
        public TransportRouteMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.TransportRouteTitle).HasMaxLength(100);
             Property(o => o.RouteStart).HasMaxLength(150);
             Property(o => o.RouteEnd).HasMaxLength(150);
             Property(o => o.AssignVehicle).HasMaxLength(500);
             ToTable("TransportRoute");
 

        }
    }
}
