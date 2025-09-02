using Assesment17_Transaction.Data;
using Assesment17_Transaction.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new TransactionData();

      
        await context.Database.MigrateAsync();

        Console.WriteLine("=== EF Core Transaction Demo ===");

        
        Console.WriteLine("\nAvailable Products:");
        foreach (var p in context.Products.ToList())
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Stock: {p.Stock}");
        }

      
        int productId = GetValidatedIntInput("\nEnter Product ID: ",
            id => context.Products.Any(p => p.Id == id),
            "Invalid product ID. Please try again.");

        int qty = GetValidatedIntInput("Enter Quantity: ",
            q => q > 0,
            "Quantity must be greater than 0.");

        
        await PurchaseProductAsync(context, productId, qty);
    }

  
    static int GetValidatedIntInput(string prompt, Func<int, bool> validate, string errorMsg)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out value) && validate(value))
            {
                return value;
            }
            Console.WriteLine(errorMsg);
        }
    }

   
    static async Task PurchaseProductAsync(TransactionData context, int productId, int qty)
    {
        using var tx = await context.Database.BeginTransactionAsync();
        try
        {
            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                await tx.RollbackAsync();
                return;
            }

            if (product.Stock < qty)
            {
                Console.WriteLine("Insufficient stock. Transaction rolled back.");
                await tx.RollbackAsync();
                return;
            }

           
            var order = new Order
            {
                Total = product.Price * qty
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();

            
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Qty = qty,
                Price = product.Price
            };
            context.OrderItems.Add(orderItem);

          
            product.Stock -= qty;

            await context.SaveChangesAsync();
            await tx.CommitAsync();

            Console.WriteLine($"\nOrder placed: {qty} x {product.Name}, Remaining stock = {product.Stock}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            await tx.RollbackAsync();
        }
    }
}
