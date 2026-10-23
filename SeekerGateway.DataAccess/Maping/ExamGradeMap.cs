using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class ExamGradeMap : EntityTypeConfiguration<ExamGrade> 
    {
        public ExamGradeMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             Property(o => o.GradeName).HasMaxLength(20);
             Property(o => o.Note).HasMaxLength(200);
             ToTable("ExamGrade");
 

        }
    }
}
