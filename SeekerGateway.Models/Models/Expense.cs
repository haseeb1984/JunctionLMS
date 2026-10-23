using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SeekerGateway.Models
{
    public class Expense
    {
        [DisplayName("S.No")] 
        public int Id { get; set; }
        [Required]
        [DisplayName("Expense Head")] 
        public int? ExpenseHeadId { get; set; }
        public virtual LedgerHead LedgerHead_ExpenseHeadId { get; set; }
        [Required]
        [DisplayName("Payment Method")] 
        public int? PaymentMethodId { get; set; }
        public virtual PaymentMethod PaymentMethod_PaymentMethodId { get; set; }
        [Required]
        [DisplayName("Amount")] 
        public Decimal Amount { get; set; }
        [Required]
        [DisplayName("Dated")] 
        public DateTime Dated { get; set; }
        [Required]
        [DisplayName("Running Year")] 
        public int RunningYearId { get; set; }
        [DisplayName("Note")] 
        public string Note { get; set; }

    }
}
