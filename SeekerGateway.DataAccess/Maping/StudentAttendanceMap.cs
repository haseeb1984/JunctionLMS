using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class StudentAttendanceMap : EntityTypeConfiguration<StudentAttendance> 
    {
        public StudentAttendanceMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.Student_StudentId).WithMany(o => o.StudentAttendance_StudentIds).HasForeignKey(o => o.StudentId).WillCascadeOnDelete(true);
             ToTable("StudentAttendance");
 

        }
    }
}
