using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoVeterinaria.Models
{
    public class Priyom
    {
        public int PriyomId { get; set; }
        public DateOnly? DataPriyom { get; set; }
        public int? PetsId { get; set; }
        public Pets? Pets { get; set; }

        public int ServicesId { get; set; }
        public Services? Services { get; set; }
        [MaxLength(100)]
        public string? Target { get; set; }
    }
}
