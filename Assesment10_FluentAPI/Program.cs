using Assesment10_FluentAPI.Data;
using Assesment10_FluentAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.Migrate();

        while (true)
        {
            Console.WriteLine("\n=== Fluent API Demo ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. List Products");
            Console.WriteLine("3. Exit");

            Console.Write("Select an option: ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": AddProduct(context); break;
                case "2": ListProducts(context); break;
                case "3": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    static void AddProduct(AppDbContext context)
    {
        string name = GetNonEmptyInput("Enter Product Name: ");
        decimal price = GetValidatedDecimal("Enter Product Price: ", 0);

        try
        {
            context.Products.Add(new Product { Name = name, Price = price });
            context.SaveChanges();
            Console.WriteLine($"Product '{name}' added successfully.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Error: Could not insert product. Ensure Name is not null.");
        }
    }

    static void ListProducts(AppDbContext context)
    {
        var products = context.Products.ToList();
        if (!products.Any())
        {
            Console.WriteLine("No products found.");
            return;
        }

        Console.WriteLine("\nProducts List:");
        foreach (var p in products)
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
    }

    // Validation Helpers
    static string GetNonEmptyInput(string prompt)
    {
        string input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine()?.Trim();
        } while (string.IsNullOrEmpty(input));
        return input;
    }

    static decimal GetValidatedDecimal(string prompt, decimal min)
    {
        decimal value;
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out value) && value >= min)
                return value;
            Console.WriteLine($"Invalid input. Enter a number >= {min}");
        }
    }
}
