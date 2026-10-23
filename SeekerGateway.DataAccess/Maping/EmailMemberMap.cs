using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class EmailMemberMap : EntityTypeConfiguration<EmailMember> 
    {
        public EmailMemberMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.EmailMessage_EmailMessageId).WithMany(o => o.EmailMember_EmailMessageIds).HasForeignKey(o => o.EmailMessageId).WillCascadeOnDelete(false);
             ToTable("EmailMember");
 

        }
    }
}
