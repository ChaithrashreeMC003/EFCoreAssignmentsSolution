using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Assesment9_TrackingChanges.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment9_TrackingChanges.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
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
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired();
            });

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# Basics", Author = "John Doe", Price = 500 },
                new Book { Id = 2, Title = "EF Core Guide", Author = "Mary Jane", Price = 700 }
            );
        }
    }
}

