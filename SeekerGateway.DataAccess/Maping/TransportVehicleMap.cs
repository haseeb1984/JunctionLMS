using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class TransportVehicleMap : EntityTypeConfiguration<TransportVehicle> 
    {
        public TransportVehicleMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.VehicleNumber).HasMaxLength(100);
             Property(o => o.VehicleModel).HasMaxLength(100);
             Property(o => o.Driver).HasMaxLength(100);
             Property(o => o.VehicleLicense).HasMaxLength(100);
             Property(o => o.VehicleContact).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(200);
             ToTable("TransportVehicle");
 

        }
    }
}
