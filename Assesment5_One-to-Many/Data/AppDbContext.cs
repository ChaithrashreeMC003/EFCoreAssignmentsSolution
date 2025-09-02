using Assesment5_One_to_Many.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment5_One_to_Many.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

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
            // Primary keys (optional, EF does this automatically)
            modelBuilder.Entity<Department>().HasKey(d => d.Id);
            modelBuilder.Entity<Employee>().HasKey(e => e.Id);

            // One-to-Many relationship via Fluent API (optional, conventions handle this)
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentId);

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" }
            );
        }
    }
}
