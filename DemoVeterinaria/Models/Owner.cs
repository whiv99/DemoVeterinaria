using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Text;

namespace DemoVeterinaria.Models
{
    public class Owner
    {
        public int OwnerId { get; set; }
        [MaxLength(100)]
        public string? FIO { get; set; }
        public string? Phone { get; set; }
        public string? Login { get; set; }
        public string? Pass { get; set; }
        public string? Role { get; set; }
        public int PetsId { get; set; }
        public Pets? Pets { get; set; }
    }
}
