using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class InvoiceMap : EntityTypeConfiguration<Invoice> 
    {
        public InvoiceMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.FromSchool).HasMaxLength(500);
             HasRequired(c => c.Student_ToStudentId).WithMany(o => o.Invoice_ToStudentIds).HasForeignKey(o => o.ToStudentId).WillCascadeOnDelete(false);
             HasOptional(c => c.PaymentMethod_PaymentMethodId).WithMany(o => o.Invoice_PaymentMethodIds).HasForeignKey(o => o.PaymentMethodId);
             Property(o => o.PaymentStatus).HasMaxLength(100);
             Property(o => o.FeesHead).HasMaxLength(100);
             ToTable("Invoice");
 

        }
    }
}
