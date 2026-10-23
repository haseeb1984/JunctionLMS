using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class MyDocumentMap : EntityTypeConfiguration<MyDocument> 
    {
        public MyDocumentMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasOptional(c => c.User_UserId).WithMany(o => o.MyDocument_UserIds).HasForeignKey(o => o.UserId);
             HasOptional(c => c.Student_StudentId).WithMany(o => o.MyDocument_StudentIds).HasForeignKey(o => o.StudentId);
             Property(o => o.Title).HasMaxLength(100);
             Property(o => o.FileName).HasMaxLength(100);
             Property(o => o.FileExtension).HasMaxLength(10);
             ToTable("MyDocument");
 

        }
    }
}
