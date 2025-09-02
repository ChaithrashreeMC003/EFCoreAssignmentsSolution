using Assesment15_Paging.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment15_Paging.Data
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
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Price).IsRequired();
            });

          
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Phone", Price = 999 },
                new Product { Id = 2, Name = "Laptop", Price = 1200 },
                new Product { Id = 3, Name = "Headphones", Price = 150 },
                new Product { Id = 4, Name = "Monitor", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Price = 100 },
                new Product { Id = 6, Name = "Mouse", Price = 50 },
                new Product { Id = 7, Name = "Printer", Price = 200 },
                new Product { Id = 8, Name = "Camera", Price = 850 },
                new Product { Id = 9, Name = "Tablet", Price = 700 },
                new Product { Id = 10, Name = "Smartwatch", Price = 400 }
            );
        }
    }
}
