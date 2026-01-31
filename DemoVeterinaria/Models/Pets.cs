using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoVeterinaria.Models
{
    public class Pets
    {
        public int PetsId { get; set; }
        [MaxLength(100)]
        public string? Species { get; set; }
        [MaxLength(100)]
        public string? Poroda { get; set; }
        [MaxLength(100)]
        public string? PetsName { get; set; }
        public DateOnly? Data { get; set; }
        [MaxLength(20)]
        public string? Photo { get; set; }

        public ICollection<Priyom>? Priyoms { get; set; }
        public ICollection<Owner>? Owner { get; set; }

    }
}
