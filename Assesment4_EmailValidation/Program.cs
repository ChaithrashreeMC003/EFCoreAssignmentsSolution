using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Assesment4_EmailValidation.Data;
using Assesment4_EmailValidation.Models;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // Create DB if not exists

        while (true)
        {
            Console.WriteLine("\n=== Customer Management ===");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. View Customers");
            Console.WriteLine("0. Exit");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCustomer(context);
                    break;
                case "2":
                    ViewCustomers(context);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddCustomer(AppDbContext context)
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        // Email input with retry until valid Gmail
        string email;
        while (true)
        {
            Console.Write("Enter Email (must be gmail.com): ");
            email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email cannot be empty. Try again.");
                continue;
            }

            var emailCheck = new EmailAddressAttribute();
            if (!emailCheck.IsValid(email))
            {
                Console.WriteLine("Invalid email format. Try again.");
                continue;
            }

            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Email must be in gmail.com domain. Try again.");
                continue;
            }

            break; // valid email
        }

        // Age input with retry until valid
        int age;
        while (true)
        {
            Console.Write("Enter Age (18-60): ");
            if (int.TryParse(Console.ReadLine(), out age))
            {
                if (age >= 18 && age <= 60)
                    break;
            }
            Console.WriteLine("Invalid age. Must be between 18 and 60. Try again.");
        }

        var customer = new Customer { Name = name, Email = email, Age = age };

        if (ValidateEntity(customer, out List<string> errors))
        {
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine("Customer added successfully!");
        }
        else
        {
            Console.WriteLine("Validation failed:");
            foreach (var err in errors)
            {
                Console.WriteLine($"- {err}");
            }
        }
    }

    static void ViewCustomers(AppDbContext context)
    {
        var customers = context.Customers.ToList();
        Console.WriteLine("\n--- Customers ---");
        foreach (var c in customers)
        {
            Console.WriteLine($"Id: {c.Id}, Name: {c.Name}, Email: {c.Email}, Age: {c.Age}");
        }
    }

    // Validation method inside Program.cs
    static bool ValidateEntity<T>(T entity, out List<string> errors)
    {
        var context = new ValidationContext(entity);
        var results = new List<ValidationResult>();
        bool valid = Validator.TryValidateObject(entity, context, results, true);

        errors = new List<string>();
        foreach (var r in results)
        {
            errors.Add(r.ErrorMessage);
        }

        return valid;
    }
}
