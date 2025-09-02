
using Assesment12_Gruoping.Data;
using Assesment12_Gruoping.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.Migrate(); // Ensure database is created

        while (true)
        {
            Console.WriteLine("\n=== Orders Aggregates Demo ===");
            Console.WriteLine("1. Add Order");
            Console.WriteLine("2. Show Total Orders Count");
            Console.WriteLine("3. Show Average Order Amount");
            Console.WriteLine("4. Show Total by Customer");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option: ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": AddOrder(context); break;
                case "2": ShowTotalOrders(context); break;
                case "3": ShowAverageOrderAmount(context); break;
                case "4": ShowTotalByCustomer(context); break;
                case "5": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    // ---- Methods ----

    static void AddOrder(AppDbContext context)
    {
        string customerName = GetNonEmptyInput("Enter customer name: ");
        decimal totalAmount = GetValidatedDecimal("Enter total amount: ");
        DateTime createdOn = new DateTime(2025, 8, 18, 10, 0, 0);

        var order = new Order
        {
            CustomerName = customerName,
            TotalAmount = totalAmount,
            CreatedOn = createdOn
        };

        context.Orders.Add(order);
        context.SaveChanges();
        Console.WriteLine($"Order for '{customerName}' added successfully.");
    }

    static void ShowTotalOrders(AppDbContext context)
    {
        int count = context.Orders.Count();
        Console.WriteLine($"\nTotal Orders: {count}");
    }

    static void ShowAverageOrderAmount(AppDbContext context)
    {
        if (context.Orders.Any())
        {
            decimal avg = context.Orders.Average(o => o.TotalAmount);
            Console.WriteLine($"\nAverage Order Amount: {avg:F2}");
        }
        else
        {
            Console.WriteLine("\nNo orders available to calculate average.");
        }
    }

    static void ShowTotalByCustomer(AppDbContext context)
    {
        var totals = context.Orders
            .GroupBy(o => o.CustomerName)
            .Select(g => new
            {
                Customer = g.Key,
                Total = g.Sum(o => o.TotalAmount)
            })
            .ToList();

        Console.WriteLine("\nTotal by Customer:");
        foreach (var item in totals)
        {
            Console.WriteLine($"- {item.Customer}: {item.Total:F2}");
        }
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

    static decimal GetValidatedDecimal(string prompt)
    {
        decimal value;
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;
            Console.WriteLine("Invalid amount. Enter a valid positive number.");
        }
    }
}
