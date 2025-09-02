using Assesment8_Notracking.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.Migrate();

        while (true)
        {
            Console.WriteLine("\n=== EF Core Tracked vs AsNoTracking Demo ===");
            Console.WriteLine("1. Show/Modify Tracked Products");
            Console.WriteLine("2. Show/Modify Untracked Products");
            Console.WriteLine("3. Exit");

            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": ShowAndModifyTrackedProducts(context); break;
                case "2": ShowAndModifyUntrackedProducts(context); break;
                case "3": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    // ---- Methods ----

    static void ShowAndModifyTrackedProducts(AppDbContext context)
    {
        var sw = Stopwatch.StartNew();
        var products = context.Products.ToList(); // Tracked
        sw.Stop();

        Console.WriteLine($"\nTracked read: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("List of Tracked Products:");
        foreach (var p in products.Take(20))
            Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Price: {p.Price}");

        Console.WriteLine("\nTry modifying a Tracked Product:");
        int id = GetValidatedInt("Enter Product Id to modify: ", 1);

        var productToModify = products.FirstOrDefault(p => p.Id == id);
        if (productToModify == null)
        {
            Console.WriteLine("Invalid Id, cannot modify.");
            return;
        }

        decimal oldPrice = productToModify.Price;
        decimal newPrice = GetValidatedDecimal($"Enter new price for {productToModify.Name}: ", 0);
        productToModify.Price = newPrice;

        context.SaveChanges(); // Will persist because entity is tracked

        Console.WriteLine($"Price changed from {oldPrice} -> {newPrice}");

        // Show change tracker states
        Console.WriteLine("\nEntity States (Change Tracker):");
        foreach (var entry in context.ChangeTracker.Entries())
            Console.WriteLine($"Entity: {entry.Entity.GetType().Name}, State: {entry.State}");
    }

    static void ShowAndModifyUntrackedProducts(AppDbContext context)
    {
        var sw = Stopwatch.StartNew();
        var products = context.Products.AsNoTracking().ToList(); // Untracked
        sw.Stop();

        Console.WriteLine($"\nAsNoTracking read: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("List of Untracked Products:");
        foreach (var p in products.Take(20))
            Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Price: {p.Price}");

        Console.WriteLine("\nTry modifying an Untracked Product:");
        int id = GetValidatedInt("Enter Product Id to modify: ", 1);

        var productToModify = products.FirstOrDefault(p => p.Id == id);
        if (productToModify == null)
        {
            Console.WriteLine("Invalid Id, cannot modify.");
            return;
        }

        decimal oldPrice = productToModify.Price;
        decimal newPrice = GetValidatedDecimal($"Enter new price for {productToModify.Name}: ", 0);
        productToModify.Price = newPrice;

        context.SaveChanges(); // Won’t persist because entity is untracked

        Console.WriteLine($"Tried changing price from {oldPrice} -> {newPrice}");
        var checkProduct = context.Products.Find(id);
        Console.WriteLine($"Actual price in DB: {checkProduct.Price} (unchanged, as expected)");
    }

    // ---- Validation Helpers ----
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
