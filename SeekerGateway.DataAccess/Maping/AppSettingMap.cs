using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class AppSettingMap : EntityTypeConfiguration<AppSetting> 
    {
        public AppSettingMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.SchoolName).HasMaxLength(100);
             Property(o => o.Address).HasMaxLength(200);
             Property(o => o.Phone).HasMaxLength(15);
             Property(o => o.Fax).HasMaxLength(20);
             Property(o => o.Email).HasMaxLength(50);
             Property(o => o.Currency).HasMaxLength(50);
             Property(o => o.CurrencySymbol).HasMaxLength(10);
             HasRequired(c => c.Language_LanguageId).WithMany(o => o.AppSetting_LanguageIds).HasForeignKey(o => o.LanguageId).WillCascadeOnDelete(false);
             Property(o => o.Logo).HasMaxLength(100);
             HasRequired(c => c.SessionYear_RunningYearId).WithMany(o => o.AppSetting_RunningYearIds).HasForeignKey(o => o.RunningYearId).WillCascadeOnDelete(false);
             Property(o => o.Location).HasMaxLength(50);
             Property(o => o.Facebook).HasMaxLength(100);
             Property(o => o.Twitter).HasMaxLength(100);
             Property(o => o.Linkedin).HasMaxLength(100);
             Property(o => o.GooglePlus).HasMaxLength(100);
             Property(o => o.Youtube).HasMaxLength(100);
             Property(o => o.Instagram).HasMaxLength(100);
             Property(o => o.Pinterest).HasMaxLength(100);
             Property(o => o.Footer).HasMaxLength(500);
             ToTable("AppSetting");
 

        }
    }
}
