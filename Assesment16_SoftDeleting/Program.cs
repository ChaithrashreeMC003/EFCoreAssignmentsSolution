
using Assesment16_SoftDeleting.Data;
using Assesment16_SoftDeleting.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new AppDbContext();
        await context.Database.MigrateAsync();

        Console.WriteLine("=== Soft Delete Demo ===");

        Console.WriteLine("\nCustomers before soft delete (default query filter applied):");
        DisplayCustomers(context.Customers.ToList());

        int customerId = GetValidatedIntInput("\nEnter Customer Id to soft delete: ",
            id => context.Customers.IgnoreQueryFilters().Any(c => c.Id == id),
            "Invalid Customer Id. Please try again.");

        var customer = await context.Customers.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == customerId);
        if (customer != null)
        {
            customer.IsDeleted = true;
            await context.SaveChangesAsync();
            Console.WriteLine($"Customer {customer.Name} soft deleted.");
        }

        Console.WriteLine("\nCustomers after soft delete (default query excludes deleted):");
        DisplayCustomers(context.Customers.ToList());

        Console.WriteLine("\nCustomers with IgnoreQueryFilters (includes deleted):");
        DisplayCustomers(context.Customers.IgnoreQueryFilters().ToList());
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

    static void DisplayCustomers(System.Collections.Generic.List<Customer> customers)
    {
        if (!customers.Any())
        {
            Console.WriteLine("No customers found.");
            return;
        }

        foreach (var c in customers)
        {
            Console.WriteLine($"Id: {c.Id}, Name: {c.Name}, IsDeleted: {c.IsDeleted}");
        }
    }
}
