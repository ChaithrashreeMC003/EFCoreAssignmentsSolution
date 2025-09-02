using Assesment9_TrackingChanges.Data;
using Assesment9_TrackingChanges.Models;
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
            Console.WriteLine("\n=== Change Tracking Demo ===");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Update Book Price");
            Console.WriteLine("3. Delete Book");
            Console.WriteLine("4. List Books");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option: ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": AddBook(context); break;
                case "2": UpdateBookPrice(context); break;
                case "3": DeleteBook(context); break;
                case "4": ListBooks(context); break;
                case "5": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    static void AddBook(AppDbContext context)
    {
        string title = GetNonEmptyInput("Enter Book Title: ");
        string author = GetNonEmptyInput("Enter Author Name: ");
        decimal price = GetValidatedDecimal("Enter Price: ", 0);

        var book = new Book { Title = title, Author = author, Price = price };

        context.Books.Add(book);
        Console.WriteLine($"Before Save: {context.Entry(book).State}"); // Added

        context.SaveChanges();
        Console.WriteLine($"After Save: {context.Entry(book).State}");  // Unchanged
    }

    static void UpdateBookPrice(AppDbContext context)
    {
        ListBooks(context);
        int id = GetValidatedInt("Enter Book ID to update price: ", 1);

        var book = context.Books.Find(id);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        decimal newPrice = GetValidatedDecimal("Enter new Price: ", 0);
        book.Price = newPrice;

        Console.WriteLine($"Before Save: {context.Entry(book).State}"); // Modified
        context.SaveChanges();
        Console.WriteLine($"After Save: {context.Entry(book).State}");  // Unchanged
    }

    static void DeleteBook(AppDbContext context)
    {
        ListBooks(context);
        int id = GetValidatedInt("Enter Book ID to delete: ", 1);

        var book = context.Books.Find(id);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        context.Books.Remove(book);
        Console.WriteLine($"Before Save: {context.Entry(book).State}"); // Deleted

        context.SaveChanges();
        Console.WriteLine($"After Save: {context.Entry(book).State}");  // Detached
    }

    static void ListBooks(AppDbContext context)
    {
        var books = context.Books.ToList();
        if (!books.Any())
        {
            Console.WriteLine("No books found.");
            return;
        }

        Console.WriteLine("\nBooks List:");
        foreach (var b in books)
            Console.WriteLine($"ID: {b.Id}, Title: {b.Title}, Author: {b.Author}, Price: {b.Price}");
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
