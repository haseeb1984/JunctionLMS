using SeekerGateway.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace SeekerGateway.Maping
{
    public class UserAttendanceMap : EntityTypeConfiguration<UserAttendance> 
    {
        public UserAttendanceMap()
        {
             HasKey(o => o.Id);
             Property(o => o.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
             HasRequired(c => c.User_UserId).WithMany(o => o.UserAttendance_UserIds).HasForeignKey(o => o.UserId).WillCascadeOnDelete(true);
             ToTable("UserAttendance");
 

        }
    }
}
