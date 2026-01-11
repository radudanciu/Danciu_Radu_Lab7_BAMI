using Danciu_Radu_Lab2_BAMI.Migrations;
using Danciu_Radu_Lab2_BAMI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Danciu_Radu_Lab2_BAMI.Data
{
    public class Danciu_Radu_Lab2_BAMIContext : DbContext
    {
        public Danciu_Radu_Lab2_BAMIContext (DbContextOptions<Danciu_Radu_Lab2_BAMIContext> options)
            : base(options)
        {
        }

        public DbSet<Danciu_Radu_Lab2_BAMI.Models.Book> Book { get; set; } = default!;
        public DbSet<Danciu_Radu_Lab2_BAMI.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Danciu_Radu_Lab2_BAMI.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Danciu_Radu_Lab2_BAMI.Models.Author> Author { get; set; } = default!;
        public DbSet<Danciu_Radu_Lab2_BAMI.Models.Order> Order { get; set; } = default!;
    }
}
