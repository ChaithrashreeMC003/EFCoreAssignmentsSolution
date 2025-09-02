using Assesment16_SoftDeleting.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment16_SoftDeleting.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        private readonly string _connectionString;

        public AppDbContext()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            modelBuilder.Entity<Customer>().HasQueryFilter(c => !c.IsDeleted);


            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Alice", IsDeleted = false },
                new Customer { Id = 2, Name = "Bob", IsDeleted = false },
                new Customer { Id = 3, Name = "Charlie", IsDeleted = false }
            );
        }

    }
}
