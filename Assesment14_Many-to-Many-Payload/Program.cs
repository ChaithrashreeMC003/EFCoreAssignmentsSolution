using Assesment14_Many_to_Many_Payload.Data;
using Assesment14_Many_to_Many_Payload.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.Migrate(); // Ensure database exists and migrations applied

        while (true)
        {
            Console.WriteLine("\n=== Student-Course Management ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Course");
            Console.WriteLine("3. Add Enrollment");
            Console.WriteLine("4. View Students with Courses & Grades");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option (1-5): ");
            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    AddStudent(context);
                    break;
                case "2":
                    AddCourse(context);
                    break;
                case "3":
                    AddEnrollment(context);
                    break;
                case "4":
                    DisplayStudents(context);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please choose 1-5.");
                    break;
            }
        }
    }

    static void AddStudent(AppDbContext context)
    {
        Console.Write("\nEnter student name: ");
        string name = Console.ReadLine()?.Trim();
        while (string.IsNullOrEmpty(name))
        {
            Console.Write("Name cannot be empty. Enter student name: ");
            name = Console.ReadLine()?.Trim();
        }

        var student = new Student { Name = name };
        context.Students.Add(student);
        context.SaveChanges();

        Console.WriteLine($"Student '{name}' added successfully with ID {student.Id}.");
    }

    static void AddCourse(AppDbContext context)
    {
        Console.Write("\nEnter course title: ");
        string title = Console.ReadLine()?.Trim();
        while (string.IsNullOrEmpty(title))
        {
            Console.Write("Title cannot be empty. Enter course title: ");
            title = Console.ReadLine()?.Trim();
        }

        var course = new Course { Title = title };
        context.Courses.Add(course);
        context.SaveChanges();

        Console.WriteLine($"Course '{title}' added successfully with ID {course.Id}.");
    }

    static void AddEnrollment(AppDbContext context)
    {
        var students = context.Students.ToList();
        if (!students.Any())
        {
            Console.WriteLine("No students available. Please add a student first.");
            return;
        }

        var courses = context.Courses.ToList();
        if (!courses.Any())
        {
            Console.WriteLine("No courses available. Please add a course first.");
            return;
        }

        Console.WriteLine("\nAvailable Students:");
        for (int i = 0; i < students.Count; i++)
            Console.WriteLine($"{i + 1}: {students[i].Name}");
        int studentIndex = GetValidatedIntInput(
            $"Select Student (1-{students.Count}): ",
            index => index >= 1 && index <= students.Count,
            "Invalid choice.");
        var student = students[studentIndex - 1];

        Console.WriteLine("\nAvailable Courses:");
        for (int i = 0; i < courses.Count; i++)
            Console.WriteLine($"{i + 1}: {courses[i].Title}");
        int courseIndex = GetValidatedIntInput(
            $"Select Course (1-{courses.Count}): ",
            index => index >= 1 && index <= courses.Count,
            "Invalid choice.");
        var course = courses[courseIndex - 1];

        if (context.Enrollments.Any(e => e.StudentId == student.Id && e.CourseId == course.Id))
        {
            Console.WriteLine("This enrollment already exists.");
            return;
        }

        Console.Write("Enter Grade: ");
        string grade = Console.ReadLine()?.Trim();
        while (string.IsNullOrEmpty(grade))
        {
            Console.WriteLine("Grade cannot be empty.");
            Console.Write("Enter Grade: ");
            grade = Console.ReadLine()?.Trim();
        }

        context.Enrollments.Add(new Enrollment
        {
            StudentId = student.Id,
            CourseId = course.Id,
            Grade = grade
        });
        context.SaveChanges();

        Console.WriteLine($"Enrollment added successfully: {student.Name} -> {course.Title} ({grade})");
    }

    static void DisplayStudents(AppDbContext context)
    {
        var students = context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ToList();

        if (!students.Any())
        {
            Console.WriteLine("No students found.");
            return;
        }

        Console.WriteLine("\n=== Students with Courses & Grades ===");
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Name}:");
            if (!student.Enrollments.Any())
            {
                Console.WriteLine("  No enrollments yet.");
            }
            else
            {
                foreach (var enrollment in student.Enrollments)
                    Console.WriteLine($"  - {enrollment.Course.Title} ({enrollment.Grade})");
            }
        }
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
}
