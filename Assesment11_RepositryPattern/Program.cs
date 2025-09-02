using Assesment11_RepositryPattern.Data;
using Assesment11_RepositryPattern.Models;
using Assesment11_RepositryPattern.Repositoires;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.Migrate();

        IProductRepository repo = new ProductRepository(context);

        while (true)
        {
            Console.WriteLine("\n=== Product Repository Demo ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Show Products Above Price");
            Console.WriteLine("3. Delete Product");
            Console.WriteLine("4. List All Products");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option: ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": AddProduct(repo); break;
                case "2": ShowProductsAbovePrice(repo); break;
                case "3": DeleteProduct(repo); break;
                case "4": ListAllProducts(repo); break;
                case "5": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    // ---- Methods ----
    static void AddProduct(IProductRepository repo)
    {
        string name = GetNonEmptyInput("Enter Product Name: ");
        decimal price = GetValidatedDecimal("Enter Product Price: ", 0);

        repo.Add(new Product { Name = name, Price = price });
        Console.WriteLine($"Product '{name}' added with price {price}");
    }

    static void ShowProductsAbovePrice(IProductRepository repo)
    {
        decimal price = GetValidatedDecimal("Show products above price: ", 0);
        var products = repo.GetAbovePrice(price);

        if (!products.Any())
        {
            Console.WriteLine($"No products found above {price}");
            return;
        }

        Console.WriteLine($"\nProducts > {price}:");
        foreach (var p in products)
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
    }

    static void DeleteProduct(IProductRepository repo)
    {
        var allProducts = repo.GetAbovePrice(0); // Get all products
        if (!allProducts.Any())
        {
            Console.WriteLine("No products available to delete.");
            return;
        }

        Console.WriteLine("\nAvailable Products:");
        foreach (var p in allProducts)
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");

        int id;
        while (true)
        {
            id = GetValidatedInt("Enter Product ID to delete: ", 1);
            if (allProducts.Any(p => p.Id == id))
                break;
            Console.WriteLine("Invalid ID. Please enter a valid product ID from the list above.");
        }

        repo.Delete(id);
        Console.WriteLine($"Product with ID {id} deleted successfully.");
    }

    static void ListAllProducts(IProductRepository repo)
    {
        var allProducts = repo.GetAbovePrice(0);
        if (!allProducts.Any())
        {
            Console.WriteLine("No products available.");
            return;
        }

        Console.WriteLine("\nAll Products:");
        foreach (var p in allProducts)
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
    }

    // ---- Validation Helpers ----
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

    static int GetValidatedInt(string prompt, int min)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out value) && value >= min)
                return value;
            Console.WriteLine($"Invalid input. Enter a number >= {min}");
        }
    }
}
