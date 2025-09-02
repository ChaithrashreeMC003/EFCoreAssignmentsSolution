using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assesment12_Gruoping.Models;
namespace Assesment12_Gruoping.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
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
            
            modelBuilder.Entity<Order>()
                .HasKey(o => o.Id);

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, CustomerName = "John", TotalAmount = 1000, CreatedOn = new DateTime(2025, 8, 18, 10, 0, 0) },
                new Order { Id = 2, CustomerName = "John", TotalAmount = 3000, CreatedOn = new DateTime(2025, 8, 18, 11, 0, 0) },
                new Order { Id = 3, CustomerName = "Mary", TotalAmount = 3500, CreatedOn = new DateTime(2025, 8, 18, 12, 0, 0) },
                new Order { Id = 4, CustomerName = "Steve", TotalAmount = 2000, CreatedOn = new DateTime(2025, 8, 18, 13, 0, 0) }
            );

        }
    }
}
