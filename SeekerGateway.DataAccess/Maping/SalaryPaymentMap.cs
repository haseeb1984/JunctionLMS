using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SalaryPaymentMap : EntityTypeConfiguration<SalaryPayment> 
    {
        public SalaryPaymentMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.SalaryGrade_SalaryGradeId).WithMany(o => o.SalaryPayment_SalaryGradeIds).HasForeignKey(o => o.SalaryGradeId).WillCascadeOnDelete(true);
             HasRequired(c => c.PaymentMethod_PaymentMethodId).WithMany(o => o.SalaryPayment_PaymentMethodIds).HasForeignKey(o => o.PaymentMethodId).WillCascadeOnDelete(false);
             HasRequired(c => c.LedgerHead_ExpenseId).WithMany(o => o.SalaryPayment_ExpenseIds).HasForeignKey(o => o.ExpenseId).WillCascadeOnDelete(false);
             Property(o => o.Note).HasMaxLength(100);
             ToTable("SalaryPayment");
 

        }
    }
}
