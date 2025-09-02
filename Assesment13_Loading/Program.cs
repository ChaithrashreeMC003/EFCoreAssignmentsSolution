using Assesment13_Loading.Data;
using Assesment13_Loading.Models;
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
            Console.WriteLine("\n=== EF Core Loading Demo ===");
            Console.WriteLine("1. Add Author");
            Console.WriteLine("2. Show Authors with Books (Eager)");
            Console.WriteLine("3. Add Book using Explicit Loading");
            Console.WriteLine("4. Show Authors with Books (Lazy)");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option: ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": AddAuthor(context); break;
                case "2": ShowAuthorsEager(context); break;
                case "3": AddBookExplicit(context); break;
                case "4": ShowAuthorsLazy(context); break;
                case "5": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    // ---- Methods ----
    static void AddAuthor(AppDbContext context)
    {
        string name = GetNonEmptyInput("Enter author name: ");
        var author = new Author { Name = name };
        context.Authors.Add(author);
        context.SaveChanges();
        Console.WriteLine($"Author '{name}' added with ID {author.Id}");
    }

    static void ShowAuthorsEager(AppDbContext context)
    {
        var authors = context.Authors.Include(a => a.Books).ToList();
        Console.WriteLine("\nEager Loading Results:");
        foreach (var author in authors)
            Console.WriteLine($"Author '{author.Name}' -> {author.Books.Count} books");
    }

    static void AddBookExplicit(AppDbContext context)
    {
        var authors = context.Authors.AsNoTracking().ToList();
        if (!authors.Any()) { Console.WriteLine("No authors found."); return; }

        Console.WriteLine("Select author to load books explicitly and add new book:");
        for (int i = 0; i < authors.Count; i++)
            Console.WriteLine($"{i + 1}: {authors[i].Name}");
        int authorIndex = GetValidatedInt($"Enter choice 1-{authors.Count}: ", 1, authors.Count);
        var selectedAuthorId = authors[authorIndex - 1].Id;

        var author = context.Authors.Single(a => a.Id == selectedAuthorId);

        // Explicitly load books
        context.Entry(author).Collection(a => a.Books).Load();

        Console.WriteLine($"\nBooks currently for '{author.Name}': {author.Books.Count}");
        foreach (var book in author.Books)
            Console.WriteLine($"- {book.Title}");

        // Add new book after explicit loading
        string title = GetNonEmptyInput("Enter new book title to add explicitly: ");
        var newBook = new Book { Title = title, AuthorId = author.Id };
        context.Books.Add(newBook);
        context.SaveChanges();

        Console.WriteLine($"Book '{title}' added to author '{author.Name}' successfully.");
    }

    static void ShowAuthorsLazy(AppDbContext context)
    {
        var authors = context.Authors.ToList(); // Lazy triggers on access
        Console.WriteLine("\nLazy Loading Results:");
        foreach (var author in authors)
            Console.WriteLine($"Author '{author.Name}' -> {author.Books.Count} books");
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

    static int GetValidatedInt(string prompt, int min, int max)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Invalid input. Enter a number between {min} and {max}");
        }
    }
}
