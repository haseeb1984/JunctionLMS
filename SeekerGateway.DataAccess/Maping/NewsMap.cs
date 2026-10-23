using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class NewsMap : EntityTypeConfiguration<News> 
    {
        public NewsMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Title).HasMaxLength(100);
             Property(o => o.NewsImage).HasMaxLength(100);
             Property(o => o.NewsText).HasMaxLength(2000);
             ToTable("News");
 

        }
    }
}
