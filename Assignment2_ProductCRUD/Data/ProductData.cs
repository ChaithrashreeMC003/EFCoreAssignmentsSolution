using Assignment2_ProductCRUD.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2_ProductCRUD.Data
{
    internal class ProductData : DbContext
    {
        public DbSet<Product> Products { get; set; }

        private readonly string _connectionString;

        public ProductData()
        {
            // Read connection string from appsettings.json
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
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 55000, Category = "Electronics" },
                new Product { Id = 2, Name = "Phone", Price = 25000, Category = "Electronics" }
            );
        }
    }
}
