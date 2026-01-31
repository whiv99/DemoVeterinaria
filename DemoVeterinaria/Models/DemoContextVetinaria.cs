using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoVeterinaria.Models
{
    class DemoContextVetinaria : DbContext
    {
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pets> Petss { get; set; }
        public DbSet<Priyom> Priyoms { get; set; }
        public DbSet<Services> Servicess { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=DemoVet;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DemoContextVetinaria()
        {
            Database.EnsureCreated();
        }
    }
}
