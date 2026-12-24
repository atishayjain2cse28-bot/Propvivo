
using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // QUERY 1: FILTER
        Console.WriteLine("\n--- QUERY 1: FILTER ---");
        PrintStudents(studentService.FilterData());

        // QUERY 2: MULTIPLE CONDITIONS
        Console.WriteLine("\n--- QUERY 2: MULTIPLE CONDITIONS ---");
        PrintStudents(studentService.FilterByDepartmentAndGpa());

        // QUERY 3: SELECT NAMES
        Console.WriteLine("\n--- QUERY 3: SELECT NAMES ---");
        foreach (var name in studentService.GetStudentNames())
            Console.WriteLine(name);

        // QUERY 4: SELECT WITH PROJECTION
        Console.WriteLine("\n--- QUERY 4: SELECT WITH PROJECTION ---");
        foreach (var student in studentService.GetStudentSummaries())
            Console.WriteLine(
                $"Name: {student.FullName}, Honors: {student.IsHonors}");

        // QUERY 5: ORDER BY
        Console.WriteLine("\n--- QUERY 5: ORDER BY ---");
        PrintStudents(studentService.SortByDepartment());

        // QUERY 6: PAGINATION
        Console.WriteLine("\n--- QUERY 6: PAGINATION ---");
        PrintStudents(studentService.Pagination());

        // QUERY 7: FIRST OR DEFAULT
        Console.WriteLine("\n--- QUERY 7: FIRST OR DEFAULT ---");
        var civilStudent = studentService.SafeSingleTimeRetrieval();

        if (civilStudent != null)
            Console.WriteLine(civilStudent);
        else
            Console.WriteLine("No student found in CIVIL department.");

        // QUERY 8: ANY AND ALL
        Console.WriteLine("\n--- QUERY 8: ANY AND ALL ---");
        var result = studentService.CheckingConditions();

        Console.WriteLine($"Any student with GPA below 7: {result.hasLowGpa}");
        Console.WriteLine($"Are all students adults: {result.isAllAreAdults}");

        // QUERY 9: JOIN
        Console.WriteLine("\n--- QUERY 9: JOIN ---");
        foreach (var detail in studentService.GetStudentCourseDetails())
            Console.WriteLine(detail);

        // QUERY 11: BASIC AGGREGATIONS
        Console.WriteLine("\n--- QUERY 11: BASIC AGGREGATIONS ---");
        var aggregation = studentService.BasicAggregations();

        Console.WriteLine($"Total CS Students: {aggregation.totalCsStudents}");
        Console.WriteLine($"Average GPA: {aggregation.averageGpa:F2}");
        Console.WriteLine($"Highest GPA: {aggregation.highestGpa}");
        Console.WriteLine($"Lowest GPA: {aggregation.lowestGpa}");

        // QUERY 12: REMOVE DUPLICATES
        Console.WriteLine("\n--- QUERY 12: REMOVE DUPLICATES ---");
        var departments = studentService.RemoveDuplicates();

        foreach (var department in departments)
            Console.WriteLine(department);

        // QUERY 13: GROUPING DATA
        Console.WriteLine("\n--- QUERY 13: GROUPING DATA ---");

        var groupedData = studentService.GroupingData();

        foreach (var group in groupedData)
        {
            Console.WriteLine(
                $"Department: {group.Department}, " +
                $"Student Count: {group.StudentCount}, " +
                $"Average GPA: {group.AverageGPA}");
        }
    }

    // DISPLAY STUDENT RECORDS
    static void PrintStudents(IEnumerable<StudentService.Student> students)
    {
        foreach (var student in students)
        {
            Console.WriteLine(
                $"ID: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, " +
                $"Age: {student.Age}, GPA: {student.GPA}");
        }
    }
}

public class StudentService
{
    // STUDENT RECORD
    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );

    // COURSE ENROLLMENT RECORD
    public record CourseEnrollment(
        int StudentId,
        string CourseName
    );

    // STUDENT SUMMARY RECORD
    public record StudentSummary(
        string FullName,
        bool IsHonors
    );

    // QUERY 13: GROUPING DATA RECORD
    public record StudentGroupingData(
        string Department,
        int StudentCount,
        decimal AverageGPA
    );

    // STUDENT DATA
    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        };
    }

    // COURSE DATA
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

    // QUERY 1: FILTER
    public List<Student> FilterData()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    // QUERY 2: MULTIPLE CONDITIONS
    public List<Student> FilterByDepartmentAndGpa()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .ToList();
    }

    // QUERY 3: SELECT NAMES
    public List<string> GetStudentNames()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Name)
            .ToList();
    }

    // QUERY 4: SELECT WITH PROJECTION
    public List<StudentSummary> GetStudentSummaries()
    {
        var students = GetStudents();

        return students
            .Select(s => new StudentSummary(
                s.Name.ToUpper(),
                s.GPA >= 8.5))
            .ToList();
    }

    // QUERY 5: ORDER BY
    public List<Student> SortByDepartment()
    {
        var students = GetStudents();

        return students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }

    // QUERY 6: PAGINATION
    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }

    // QUERY 7: FIRST OR DEFAULT
    public Student? SafeSingleTimeRetrieval()
    {
        var students = GetStudents();

        return students.FirstOrDefault(
            s => s.Department == "CIVIL");
    }

    // QUERY 8: ANY AND ALL
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }

    // QUERY 9: JOIN
    public List<string> GetStudentCourseDetails()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        return students
            .Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) =>
                    $"{student.Name} - {enrollment.CourseName}")
            .ToList();
    }

    // QUERY 11: BASIC AGGREGATIONS
    public (int totalCsStudents, double averageGpa,
            double highestGpa, double lowestGpa)
        BasicAggregations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");

        double avgGpa = students.Average(s => s.GPA);

        double highestGpa = students.Max(s => s.GPA);

        double lowestGpa = students.Min(s => s.GPA);

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }

    // QUERY 12: REMOVE DUPLICATES
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }

    // QUERY 13: GROUPING DATA
    // Group students by department and calculate average GPA.
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return students
            .GroupBy(s => s.Department)
            .Select(group => new StudentGroupingData(
                group.Key,
                group.Count(),
                Convert.ToDecimal(
                    Math.Round(group.Average(s => s.GPA), 2))
            ))
            .ToList();
    }
}
