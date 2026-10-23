using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class SalaryGradeMap : EntityTypeConfiguration<SalaryGrade> 
    {
        public SalaryGradeMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.Name).HasMaxLength(100);
             Property(o => o.ShortNote).HasMaxLength(100);
             ToTable("SalaryGrade");
 

        }
    }
}
