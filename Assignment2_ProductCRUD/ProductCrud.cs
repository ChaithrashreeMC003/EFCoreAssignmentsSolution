using Assignment2_ProductCRUD.Data;
using Assignment2_ProductCRUD.Model;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
class ProductCrud
{
    static void Main()
    {
        using var context = new ProductData();
        context.Database.EnsureCreated();
        var emp = context.Products.FirstOrDefault(p => p.Name == "Laptop");

        int choice;
        do
        {
            Console.WriteLine("\n--- PRODUCT CRUD MENU ---");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View All Products");
            Console.WriteLine("3. Update Product Price");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Exit");
            Console.Write("Choose option: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid choice!");
                continue;
            }

            switch (choice)
            {
                case 1: AddProduct(context); break;
                case 2: GetAll(context); break;
                case 3: UpdatePrice(context); break;
                case 4: DeleteProduct(context); break;
                case 5: Console.WriteLine("Exiting..."); break;
                default: Console.WriteLine("Invalid option."); break;
            }

        } while (choice != 5);
       
    }

    
    static void AddProduct(ProductData context)
    {
        Console.WriteLine("\n--- Add New Product ---");

        string name;
        while (true)
        {
            Console.Write("Name: ");
            name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) break;
            Console.WriteLine("Name cannot be empty. Try again.");
        }

        decimal price;
        while (true)
        {
            Console.Write("Price: ");
            if (decimal.TryParse(Console.ReadLine(), out price) && price > 0) break;
            Console.WriteLine("Invalid price. Please enter a positive number.");
        }

        string category;
        while (true)
        {
            Console.Write("Category: ");
            category = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(category)) break;
            Console.WriteLine("Category cannot be empty. Try again.");
        }

        var product = new Product { Name = name, Price = price, Category = category };

        if (context.Products.Any(p => p.Name == product.Name))
        {
            Console.WriteLine("Product already exists. Please enter a different name.");
            return; 
        }

        context.Products.Add(product);
        context.SaveChanges();

        Console.WriteLine($"\nAdded: {product.Name} ({product.Price})");
    }

    
    static void GetAll(ProductData context)
    {
        var products = context.Products.ToList();
        if (products.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }

        Console.WriteLine("\n--- Product List ---");
        foreach (var p in products)
            Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} ({p.Category})");
    }

    
    static void UpdatePrice(ProductData context)
    {
        GetAll(context);

        Console.Write("\nEnter Product Id to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Id.");
            return;
        }

        var product = context.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.Write("Enter new price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice) || newPrice <= 0)
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        product.Price = newPrice;
        context.SaveChanges();

        Console.WriteLine($"Updated: {product.Name} -> {product.Price}");
    }

    // ✅ Delete
    static void DeleteProduct(ProductData context)
    {
        GetAll(context);

        Console.Write("\nEnter Product Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Id.");
            return;
        }

        var product = context.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        context.Products.Remove(product);
        context.SaveChanges();

        Console.WriteLine($"Deleted: {product.Name}");
    }

}