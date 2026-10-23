using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class LibraryIssueAndReturnMap : EntityTypeConfiguration<LibraryIssueAndReturn> 
    {
        public LibraryIssueAndReturnMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.LibraryBook_LibraryBookId).WithMany(o => o.LibraryIssueAndReturn_LibraryBookIds).HasForeignKey(o => o.LibraryBookId).WillCascadeOnDelete(false);
             HasRequired(c => c.LibraryMember_LibraryMemberId).WithMany(o => o.LibraryIssueAndReturn_LibraryMemberIds).HasForeignKey(o => o.LibraryMemberId).WillCascadeOnDelete(false);
             ToTable("LibraryIssueAndReturn");
 

        }
    }
}
