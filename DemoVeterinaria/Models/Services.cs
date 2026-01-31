using System;
using System.Collections.Generic;
using System.Text;

namespace DemoVeterinaria.Models
{
    public class Services
    {
        public int ServicesId { get; set; }
        public string? ServicesName { get; set; }
        public int? Prise { get; set; }

        public ICollection<Priyom>? Priyoms { get; set; }
    }
}
