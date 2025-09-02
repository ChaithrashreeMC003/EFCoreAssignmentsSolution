using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assesment8_Notracking.Models;

namespace Assesment8_Notracking.Data
{
    internal class AppDbContext: DbContext
    {
        public DbSet<Product> Products { get; set; }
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
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired();
            });


            var rnd = new Random();
            var products = Enumerable.Range(1, 10)
                .Select(i => new Product
                {
                    Id = i,
                    Name = $"Product {i}",
                    Price = rnd.Next(10, 10)
                }).ToArray();

            modelBuilder.Entity<Product>().HasData(products);
        }
    }
}
