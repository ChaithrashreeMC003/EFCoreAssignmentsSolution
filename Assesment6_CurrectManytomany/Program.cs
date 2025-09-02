using Assesment6_CurrectManytomany.Data;
using Assesment6_CurrectManytomany.Models;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // Create DB if not exists

        while (true)
        {
            Console.WriteLine("\n=== School Menu ===");
            Console.WriteLine("1. List all students and courses");
            Console.WriteLine("2. Add new student");
            Console.WriteLine("3. Add new course");
            Console.WriteLine("4. Enroll student in course");
            Console.WriteLine("5. Exit");
            Console.Write("Select option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ListStudents(context);
                    break;
                case "2":
                    AddStudent(context);
                    break;
                case "3":
                    AddCourse(context);
                    break;
                case "4":
                    EnrollStudent(context);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ListStudents(AppDbContext context)
    {
        var students = context.Students
            .Select(s => new { s.Name, Courses = s.Courses.Select(c => c.Title) })
            .ToList();

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name} -> Courses: {string.Join(", ", s.Courses)}");
        }
    }

    static void AddStudent(AppDbContext context)
    {
        string name = ReadNonEmptyString("Enter student name: ");
        var student = new Student { Name = name };
        context.Students.Add(student);
        context.SaveChanges();
        Console.WriteLine("Student added.");
    }

    static void AddCourse(AppDbContext context)
    {
        string title = ReadNonEmptyString("Enter course title: ");
        var course = new Course { Title = title };
        context.Courses.Add(course);
        context.SaveChanges();
        Console.WriteLine("Course added.");
    }

    static void EnrollStudent(AppDbContext context)
    {
        var students = context.Students.ToList();
        var courses = context.Courses.ToList();

        if (!students.Any() || !courses.Any())
        {
            Console.WriteLine("No students or courses available.");
            return;
        }

        Console.WriteLine("Select student:");
        for (int i = 0; i < students.Count; i++)
            Console.WriteLine($"{i + 1}. {students[i].Name}");
        int sIndex = ReadIntInRange("Enter number: ", 1, students.Count) - 1;

        Console.WriteLine("Select course:");
        for (int i = 0; i < courses.Count; i++)
            Console.WriteLine($"{i + 1}. {courses[i].Title}");
        int cIndex = ReadIntInRange("Enter number: ", 1, courses.Count) - 1;

        students[sIndex].Courses.Add(courses[cIndex]);
        context.SaveChanges();
        Console.WriteLine($"{students[sIndex].Name} enrolled in {courses[cIndex].Title}.");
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
