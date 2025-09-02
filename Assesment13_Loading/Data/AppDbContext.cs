using Assesment13_Loading.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment13_Loading.Data
{
    internal class AppDbContext: DbContext
    {
        public DbSet<Author> Authors { get; set; }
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
            optionsBuilder.UseLazyLoadingProxies().UseSqlite(_connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasKey(a => a.Id);
            modelBuilder.Entity<Book>().HasKey(b => b.Id);

            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);

            // --- Seed Data ---
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Martin" },
                new Author { Id = 2, Name = "Jane" },
                new Author { Id = 3, Name = "John" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# in Depth", AuthorId = 1 },
                new Book { Id = 2, Title = "ASP.NET Core Guide", AuthorId = 1 },
                new Book { Id = 3, Title = "LINQ Fundamentals", AuthorId = 2 },
                new Book { Id = 4, Title = "EF Core Essentials", AuthorId = 2 },
                new Book { Id = 5, Title = "Design Patterns", AuthorId = 3 }
            );
        }
    }
}
