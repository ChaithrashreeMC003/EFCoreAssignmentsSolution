using Assesment3_BookNew.Data;
using Assesment3_BookNew.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // Create DB if not exists

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Book Management Menu");
            Console.WriteLine("1 Add Book");
            Console.WriteLine("2 View All Books");
            Console.WriteLine("3 Filter Books Price greater than or equal to 300");
            Console.WriteLine("0 Exit");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddBook(context);
                    break;
                case "2":
                    ViewAllBooks(context);
                    break;
                case "3":
                    FilterBooks(context);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }

    static void AddBook(AppDbContext context)
    {
        Console.Write("Enter Title: ");
        string title = Console.ReadLine();

        Console.Write("Enter Author: ");
        string author = Console.ReadLine();

        decimal price;
        while (true)
        {
            Console.Write("Enter Price: ");
            if (decimal.TryParse(Console.ReadLine(), out price) && price > 0)
                break;
            Console.WriteLine("Invalid price Enter again");
        }

        var book = new Book { Title = title, Author = author, Price = price };

        if (ValidateEntity(book, out List<string> errors))
        {
            context.Books.Add(book);
            context.SaveChanges();
            Console.WriteLine("Book added successfully");
        }
        else
        {
            Console.WriteLine("Validation failed");
            foreach (var err in errors)
            {
                Console.WriteLine(err);
            }
        }
    }

    static void ViewAllBooks(AppDbContext context)
    {
        var books = context.Books.ToList();
        Console.WriteLine();
        Console.WriteLine("All Books");
        foreach (var b in books)
        {
            Console.WriteLine($"Id {b.Id} Title {b.Title} Author {b.Author} Price {b.Price}");
        }
    }

    static void FilterBooks(AppDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("Books with Price greater than or equal to 300 ordered by Price descending");

        var filtered = context.Books
            .Where(b => b.Price >= 300)
            .OrderByDescending(b => b.Price)
            .Select(b => new { b.Title, b.Price })
            .ToList();

        foreach (var b in filtered)
        {
            Console.WriteLine($"{b.Title} {b.Price}");
        }
    }

    // ✅ Validation method inside Program.cs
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
