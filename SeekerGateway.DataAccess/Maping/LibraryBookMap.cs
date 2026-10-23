using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class LibraryBookMap : EntityTypeConfiguration<LibraryBook> 
    {
        public LibraryBookMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.BookTitle).HasMaxLength(100);
             Property(o => o.BookId).HasMaxLength(100);
             Property(o => o.ISBNNo).HasMaxLength(100);
             Property(o => o.Edition).HasMaxLength(100);
             Property(o => o.Author).HasMaxLength(100);
             Property(o => o.Language).HasMaxLength(100);
             Property(o => o.Price).HasMaxLength(50);
             Property(o => o.AlmiraNo).HasMaxLength(100);
             Property(o => o.CoverPicture).HasMaxLength(100);
             ToTable("LibraryBook");
 

        }
    }
}
