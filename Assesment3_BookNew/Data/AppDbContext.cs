using Assesment3_BookNew.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment3_BookNew.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        private readonly string _connectionString;

        public AppDbContext()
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
            modelBuilder.Entity<Book>().HasKey(b => b.Id);

            
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# Basics", Author = "John", Price = 250 },
                new Book { Id = 2, Title = "Advanced C#", Author = "Jane", Price = 400 },
                new Book { Id = 3, Title = "EF Core Guide", Author = "Bob", Price = 350 }
            );
        }
    }
}
