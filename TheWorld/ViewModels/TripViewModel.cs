using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TheWorld.ViewModels
{
    public class TripViewModel
    {
        [Required]
        public string Name { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        //public int StopCount { get; set; } // maybe add this later
    }
}
