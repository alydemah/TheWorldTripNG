using System;
using System.ComponentModel.DataAnnotations;

namespace TheWorld.Models
{
    public class Stop
    {

        public int Id { get; set;}

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int Order { get; set; }

        public DateTime Arrival { get; set; }

        // TODO: maybe add a description field later??


    }
}