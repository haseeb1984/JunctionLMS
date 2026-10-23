using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeekerGateway.ModelDto
{
    public class HomeDto
    {
        public int User { get; set; }
        public int Role { get; set; }
        public int Employee { get; set; }
        public int Guardian { get; set; }
        public int Student { get; set; }
        public int Assignment { get; set; }
        public int LibraryMember { get; set; }
        public int TransportMember { get; set; }
        public int HostelMember { get; set; }
        public int Notice { get; set; }
        public int News { get; set; }
        public int Visitor { get; set; }
        public Nullable<decimal> Income { get; set; }
        public Nullable<decimal> Expense { get; set; }
        public int FileManager { get; set; }
        public int EmailMessage { get; set; }


        public int Teacher { get; set; }
        public int Accountant { get; set; }
        public int Librarian { get; set; }
        public int Receptioniast { get; set; }
        public int Servent { get; set; }
    }
   
}
