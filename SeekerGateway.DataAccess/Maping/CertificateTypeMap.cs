using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class CertificateTypeMap : EntityTypeConfiguration<CertificateType> 
    {
        public CertificateTypeMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.CertificateName).HasMaxLength(100);
             Property(o => o.SchoolName).HasMaxLength(100);
             Property(o => o.CertificateText).HasMaxLength(500);
             Property(o => o.FooterLeftText).HasMaxLength(100);
             Property(o => o.FooterMiddleText).HasMaxLength(100);
             Property(o => o.FooterRightText).HasMaxLength(100);
             Property(o => o.Background).HasMaxLength(100);
             ToTable("CertificateType");
 

        }
    }
}
