using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class LedgerHeadMap : EntityTypeConfiguration<LedgerHead> 
    {
        public LedgerHeadMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Head).HasMaxLength(100);
             Property(o => o.Note).HasMaxLength(200);
             HasOptional(c => c.LedgerHead2).WithMany(o => o.LedgerHead_ParentIds).HasForeignKey(o => o.ParentId);
             ToTable("LedgerHead");
 

        }
    }
}
