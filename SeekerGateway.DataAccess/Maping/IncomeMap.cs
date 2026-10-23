using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class IncomeMap : EntityTypeConfiguration<Income> 
    {
        public IncomeMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.LedgerHead_IncomeHeadId).WithMany(o => o.Income_IncomeHeadIds).HasForeignKey(o => o.IncomeHeadId).WillCascadeOnDelete(false);
             HasRequired(c => c.PaymentMethod_PaymentMethodId).WithMany(o => o.Income_PaymentMethodIds).HasForeignKey(o => o.PaymentMethodId).WillCascadeOnDelete(false);
             HasRequired(c => c.SessionYear_RunningYearId).WithMany(o => o.Income_RunningYearIds).HasForeignKey(o => o.RunningYearId).WillCascadeOnDelete(false);
             Property(o => o.Note).HasMaxLength(100);
             ToTable("Income");
 

        }
    }
}
