using Assesment6_CurrectManytomany.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment6_CurrectManytomany.Data
{
    internal class AppDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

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
            // Optional: Configure primary keys explicitly (EF does it by default)
            modelBuilder.Entity<Student>().HasKey(s => s.Id);
            modelBuilder.Entity<Course>().HasKey(c => c.Id);

            // Seed data
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Math" },
                new Course { Id = 2, Title = "Science" }
            );

            // Seed Many-to-Many relationship using join table
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .UsingEntity(j => j.HasData(
                    new { StudentsId = 1, CoursesId = 1 },
                    new { StudentsId = 1, CoursesId = 2 }
                ));
        }
    }
}
