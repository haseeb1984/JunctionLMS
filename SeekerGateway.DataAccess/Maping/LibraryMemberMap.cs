using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class LibraryMemberMap : EntityTypeConfiguration<LibraryMember> 
    {
        public LibraryMemberMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.LibraryId).HasMaxLength(100);
             HasOptional(c => c.User_UserId).WithMany(o => o.LibraryMember_UserIds).HasForeignKey(o => o.UserId);
             HasOptional(c => c.Student_StudentId).WithMany(o => o.LibraryMember_StudentIds).HasForeignKey(o => o.StudentId);
             ToTable("LibraryMember");
 

        }
    }
}
