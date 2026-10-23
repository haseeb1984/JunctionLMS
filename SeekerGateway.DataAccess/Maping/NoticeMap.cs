using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class NoticeMap : EntityTypeConfiguration<Notice> 
    {
        public NoticeMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Title).HasMaxLength(100);
             HasRequired(c => c.Role_NoticeForRoleId).WithMany(o => o.Notice_NoticeForRoleIds).HasForeignKey(o => o.NoticeForRoleId).WillCascadeOnDelete(false);
             Property(o => o.Details).HasMaxLength(1000);
             ToTable("Notice");
 

        }
    }
}
