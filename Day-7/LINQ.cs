#:property PublishAot=false
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        var filteredStudents = studentService.FilterData();

        Console.WriteLine("CS Department Students:");

        foreach (var student in filteredStudents)
        {
            Console.WriteLine(
                $"{student.Id} - {student.Name} - {student.Department} - {student.Age} - {student.GPA}"
            );
        }
    }
}

public class StudentService
{
    // Record is a reference type introduced in C# 9.
    // It provides value-based equality and reduces boilerplate code.
    // Positional records automatically generate properties and constructors.

    // DTO (Data Transfer Object) records
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Returns all student records
    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav",  "CS",   20, 8.9),
            new(2, "Priya",  "CS",   21, 9.4),
            new(3, "Rohan",  "ECE",  22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS",   23, 6.5),
            new(6, "Neha",   "ECE",  21, 8.9),
            new(7, "Kabir",  "MECH", 22, 7.8)
        };
    }

    // Returns course enrollment records
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    // Filters students belonging to CS department
    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");

        return csStudents.ToList();
    }
    
}