using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SettingMap : EntityTypeConfiguration<Setting> 
    {
        public SettingMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.SettingKey).HasMaxLength(100);
             Property(o => o.SettingValue).HasMaxLength(500);
             Property(o => o.SettingGroup).HasMaxLength(100);
             ToTable("Setting");
 

        }
    }
}
