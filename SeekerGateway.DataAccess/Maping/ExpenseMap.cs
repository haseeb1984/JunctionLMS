using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExpenseMap : EntityTypeConfiguration<Expense> 
    {
        public ExpenseMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.LedgerHead_ExpenseHeadId).WithMany(o => o.Expense_ExpenseHeadIds).HasForeignKey(o => o.ExpenseHeadId).WillCascadeOnDelete(false);
             HasRequired(c => c.PaymentMethod_PaymentMethodId).WithMany(o => o.Expense_PaymentMethodIds).HasForeignKey(o => o.PaymentMethodId).WillCascadeOnDelete(false);
             Property(o => o.Note).HasMaxLength(100);
             ToTable("Expense");
 

        }
    }
}
