using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class HostelMap : EntityTypeConfiguration<Hostel> 
    {
        public HostelMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.HostelName).HasMaxLength(100);
             HasRequired(c => c.HostelType_HostelTypeId).WithMany(o => o.Hostel_HostelTypeIds).HasForeignKey(o => o.HostelTypeId).WillCascadeOnDelete(false);
             Property(o => o.Address).HasMaxLength(200);
             Property(o => o.ContactNumber).HasMaxLength(15);
             Property(o => o.Note).HasMaxLength(200);
             ToTable("Hostel");
 

        }
    }
}
