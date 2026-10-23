using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SeekerGateway.Models
{
    public class MDay
    {
        [DisplayName("S.No")] 
        public int Id { get; set; }
        [Required]
        [StringLength(20)] 
        [DisplayName("Name")] 
        public string Name { get; set; }
        public virtual ICollection<ClassRoutine> ClassRoutine_DayIds { get; set; }

    }
}
