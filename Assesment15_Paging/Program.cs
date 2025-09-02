using Assesment15_Paging.Data;
using Assesment15_Paging.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        context.Database.Migrate();

       
        Console.Write("\nDo you want to add a new product? (y/n): ");
        string choice = Console.ReadLine()?.Trim().ToLower();
        if (choice == "y")
        {
            AddNewProduct(context);
        }

        
        int pageSize = GetValidatedIntInput(
            "\nEnter page size (number of products per page): ",
            size => size > 0,
            "Page size must be a positive number."
        );

       
        int totalProducts = context.Products.Count();
        int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

        Console.WriteLine($"\nTotal Products: {totalProducts}");
        Console.WriteLine($"Total Pages: {totalPages}");

        
        while (true)
        {
            int page = GetValidatedIntInput(
                $"\nEnter page number (1 to {totalPages}, or 0 to exit): ",
                p => p >= 0 && p <= totalPages,
                "Invalid page number. Please try again."
            );

            if (page == 0)
            {
                Console.WriteLine("Exiting pagination...");
                break;
            }

            
            var pagedProducts = context.Products
                .OrderByDescending(p => (double)p.Price)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Name = p.Name,
                    Price = p.Price
                })
                .ToList();

            Console.WriteLine($"\nPage {page}:");
            foreach (var product in pagedProducts)
            {
                Console.WriteLine($"{product.Name} ({product.Price})");
            }
        }
    }

    
    static int GetValidatedIntInput(string prompt, Func<int, bool> validate, string errorMsg)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out value) && validate(value))
                return value;

            Console.WriteLine(errorMsg);
        }
    }

    
    static decimal GetValidatedDecimalInput(string prompt, Func<decimal, bool> validate, string errorMsg)
    {
        decimal value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out value) && validate(value))
                return value;

            Console.WriteLine(errorMsg);
        }
    }

    
    static void AddNewProduct(AppDbContext context)
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine()?.Trim();
        while (string.IsNullOrEmpty(name) || name.Length > 100)
        {
            Console.WriteLine("Invalid name. Must not be empty and max 100 characters.");
            Console.Write("Enter Product Name: ");
            name = Console.ReadLine()?.Trim();
        }

        decimal price = GetValidatedDecimalInput(
            "Enter Product Price: ",
            p => p > 0,
            "Price must be a positive number."
        );

        var newProduct = new Product { Name = name, Price = price };
        context.Products.Add(newProduct);
        context.SaveChanges();

        Console.WriteLine($"Product {name} added successfully.");
    }
}
