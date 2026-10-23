using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class NotificationMap : EntityTypeConfiguration<Notification> 
    {
        public NotificationMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.TableName).HasMaxLength(100);
             Property(o => o.Details).HasMaxLength(200);
             Property(o => o.ProcessToUrl).HasMaxLength(200);
             ToTable("Notification");
 

        }
    }
}
