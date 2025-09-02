using Assesment5_One_to_Many.Data;
using Assesment5_One_to_Many.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // create DB if not exists

        while (true)
        {
            Console.WriteLine("\n=== Company Menu ===");
            Console.WriteLine("1. List all departments and employees");
            Console.WriteLine("2. Add department");
            Console.WriteLine("3. Add employee");
            Console.WriteLine("4. Exit");
            Console.Write("Select option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ListDepartments(context);
                    break;
                case "2":
                    AddDepartment(context);
                    break;
                case "3":
                    AddEmployee(context);
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ListDepartments(AppDbContext context)
    {
        var departments = context.Departments
            .Include(d => d.Employees) // eager-load employees
            .ToList();

        foreach (var d in departments)
        {
            Console.WriteLine($"Department: {d.Name}");
            Console.WriteLine("Employees:");
            foreach (var e in d.Employees)
            {
                Console.WriteLine($"- {e.Name}");
            }
        }
    }

    static void AddDepartment(AppDbContext context)
    {
        string name = ReadNonEmptyString("Enter department name: ");
        var department = new Department { Name = name };
        context.Departments.Add(department);
        context.SaveChanges();
        Console.WriteLine("Department added.");
    }

    static void AddEmployee(AppDbContext context)
    {
        var departments = context.Departments.ToList();
        if (!departments.Any())
        {
            Console.WriteLine("No departments available.");
            return;
        }

        Console.WriteLine("Select department:");
        for (int i = 0; i < departments.Count; i++)
            Console.WriteLine($"{i + 1}. {departments[i].Name}");
        int dIndex = ReadIntInRange("Enter number: ", 1, departments.Count) - 1;

        string name = ReadNonEmptyString("Enter employee name: ");
        var employee = new Employee { Name = name, DepartmentId = departments[dIndex].Id };
        context.Employees.Add(employee);
        context.SaveChanges();
        Console.WriteLine("Employee added.");
    }

    // Helper methods
    static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            Console.WriteLine("Input cannot be empty.");
        }
    }

    static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Enter a number between {min} and {max}.");
        }
    }
}
