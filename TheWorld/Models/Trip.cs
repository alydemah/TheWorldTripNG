using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TheWorld.Models
{
    public class Trip
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        public DateTime DateCreated { get; set; }

        [Required]
        public string UserName { get; set; }

        public ICollection<Stop> Stops { get; set; }



    }
}
