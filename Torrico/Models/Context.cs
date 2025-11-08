using Microsoft.EntityFrameworkCore;
using System;
using Torrico.Models;

namespace Torrico.Models



{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        public DbSet<Person> Peeople { get; set; }
        public DbSet<Torrico.Models.Products> Products { get; set; } = default!;
        public DbSet<Torrico.Models.Customers> Customers { get; set; } = default!;
    }
}
