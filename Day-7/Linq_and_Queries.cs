
using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    static void Main()
    {
        StudentService service = new StudentService();

        // QUERY 1
        Console.WriteLine("\n--- QUERY 1: FILTER DATA ---");
        foreach (var s in service.FilterData())
            Console.WriteLine(s.Name);

        // QUERY 2
        Console.WriteLine("\n--- QUERY 2: FILTER BY DEPARTMENT AND GPA ---");
        foreach (var s in service.FilterByDepartmentAndGpa())
            Console.WriteLine($"{s.Name} - {s.GPA}");

        // QUERY 3
        Console.WriteLine("\n--- QUERY 3: GET STUDENT NAMES ---");
        foreach (var name in service.GetStudentNames())
            Console.WriteLine(name);

        // QUERY 4
        Console.WriteLine("\n--- QUERY 4: STUDENT SUMMARIES ---");
        foreach (var s in service.GetStudentSummaries())
            Console.WriteLine($"{s.FullName} - Honors: {s.IsHonors}");

        // QUERY 5
        Console.WriteLine("\n--- QUERY 5: SORT BY DEPARTMENT ---");
        foreach (var s in service.SortByDepartment())
            Console.WriteLine($"{s.Name} - {s.Department} - {s.GPA}");

        // QUERY 6
        Console.WriteLine("\n--- QUERY 6: TOP STUDENTS ---");
        foreach (var s in service.FindTopStudents())
            Console.WriteLine($"{s.Name} - {s.GPA}");

        // QUERY 7
        Console.WriteLine("\n--- QUERY 7: PAGINATION ---");
        foreach (var s in service.Pagination())
            Console.WriteLine($"{s.Name} - {s.GPA}");

        // QUERY 8
        Console.WriteLine("\n--- QUERY 8: FIRST OR DEFAULT ---");
        var student = service.SafeSingleItemRetrieval();
        Console.WriteLine(student?.Name ?? "No student found");

        // QUERY 9
        Console.WriteLine("\n--- QUERY 9: SINGLE OR DEFAULT ---");
        var studentById = service.FindStudentById(2);
        Console.WriteLine(studentById?.Name ?? "No student found");

        // QUERY 10
        Console.WriteLine("\n--- QUERY 10: CHECKING CONDITIONS ---");
        var conditions = service.CheckingConditions();
        Console.WriteLine($"Has Low GPA: {conditions.hasLowGpa}");
        Console.WriteLine($"All Are Adults: {conditions.isAllAreAdults}");

        // QUERY 11
        Console.WriteLine("\n--- QUERY 11: BASIC AGGREGATIONS ---");
        var aggregation = service.BasicAggregations();
        Console.WriteLine($"CS Count: {aggregation.totalCsStudents}");
        Console.WriteLine($"Average GPA: {aggregation.averageGpa}");
        Console.WriteLine($"Highest GPA: {aggregation.highestGpa}");
        Console.WriteLine($"Lowest GPA: {aggregation.lowestGpa}");

        // QUERY 12
        Console.WriteLine("\n--- QUERY 12: REMOVE DUPLICATES ---");
        foreach (var department in service.RemoveDuplicates())
            Console.WriteLine(department);

        // QUERY 13
        Console.WriteLine("\n--- QUERY 13: INNER JOIN ---");
        foreach (var item in service.InnerJoin())
            Console.WriteLine($"{item.StudentName} - {item.CourseName}");

        // QUERY 14
        Console.WriteLine("\n--- QUERY 14: GROUPING DATA ---");
        foreach (var group in service.GroupingData())
        {
            Console.WriteLine(
                $"{group.Department} - Count: {group.StudentCount}, Average GPA: {group.AverageGpa}");
        }

        // QUERY 15
        Console.WriteLine("\n--- QUERY 15: SELECT MANY ---");
        foreach (var skill in service.FlatteningNestedCollections())
            Console.WriteLine(skill);
    }
}


// ==================================================
// STUDENT SERVICE
// ==================================================

public class StudentService
{
    // DTO RECORDS

    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );

    public record CourseEnrollment(
        int StudentId,
        string CourseName
    );

    public record StudentCourse(
        string StudentName,
        string CourseName
    );

    public record StudentSummary(
        string FullName,
        bool IsHonors
    );

    public record DepartmentSummary(
        string Department,
        int StudentCount,
        double AverageGpa
    );


    // COLLECTIONS

    private readonly List<Student> students;
    private readonly List<CourseEnrollment> enrollments;


    // CONSTRUCTOR

    public StudentService()
    {
        students = GetStudents();
        enrollments = GetCourseEnrollments();
    }


    // STUDENT DATA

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


    // COURSE ENROLLMENT DATA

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


    // ==================================================
    // QUERY 1 - FILTER DATA (Where)
    // Goal: Find all Computer Science students.
    // ==================================================

    public List<Student> FilterData()
    {
        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }


    // ==================================================
    // QUERY 2 - FILTER BY DEPARTMENT AND GPA
    // Goal: Find CS students whose GPA is above 8.5.
    // ==================================================

    public List<Student> FilterByDepartmentAndGpa()
    {
        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .ToList();
    }


    // ==================================================
    // QUERY 3 - GET STUDENT NAMES (Select)
    // Goal: Retrieve only student names.
    // ==================================================

    public List<string> GetStudentNames()
    {
        return students
            .Select(s => s.Name)
            .ToList();
    }


    // ==================================================
    // QUERY 4 - STUDENT SUMMARIES (Select)
    // Goal: Create a summary containing name and honors status.
    // ==================================================

    public List<StudentSummary> GetStudentSummaries()
    {
        return students
            .Select(s => new StudentSummary(
                s.Name.ToUpper(),
                s.GPA >= 8.5
            ))
            .ToList();
    }


    // ==================================================
    // QUERY 5 - SORT BY DEPARTMENT
    // Goal: Sort by department and GPA descending.
    // ==================================================

    public List<Student> SortByDepartment()
    {
        return students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }


    // ==================================================
    // QUERY 6 - FIND TOP STUDENTS
    // Goal: Find the top 3 students based on GPA.
    // ==================================================

    public List<Student> FindTopStudents()
    {
        return students
            .OrderByDescending(s => s.GPA)
            .Take(3)
            .ToList();
    }


    // ==================================================
    // QUERY 7 - PAGINATION (Skip and Take)
    // Goal: Skip the first student and take the next 2.
    // ==================================================

    public List<Student> Pagination()
    {
        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }


    // ==================================================
    // QUERY 8 - SAFE SINGLE ITEM LOOKUP (FirstOrDefault)
    // Goal: Find the first CIVIL student or return null.
    // ==================================================

    public Student? SafeSingleItemRetrieval()
    {
        return students
            .FirstOrDefault(s => s.Department == "CIVIL");
    }


    // ==================================================
    // QUERY 9 - SINGLE OR DEFAULT
    // Goal: Find a student using a unique ID.
    // ==================================================

    public Student? FindStudentById(int id)
    {
        return students
            .SingleOrDefault(s => s.Id == id);
    }


    // ==================================================
    // QUERY 10 - CHECKING CONDITIONS (Any and All)
    // Goal: Check low GPA and adult conditions.
    // ==================================================

    public (bool hasLowGpa, bool isAllAreAdults)
        CheckingConditions()
    {
        bool hasLowGpa = students
            .Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students
            .All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }


    // ==================================================
    // QUERY 11 - BASIC AGGREGATIONS
    // Goal: Count, Average, Max and Min GPA.
    // ==================================================

    public (
        int totalCsStudents,
        double averageGpa,
        double highestGpa,
        double lowestGpa
    ) BasicAggregations()
    {
        int csCount = students
            .Count(s => s.Department == "CS");

        double avgGpa = students
            .Average(s => s.GPA);

        double highestGpa = students
            .Max(s => s.GPA);

        double lowestGpa = students
            .Min(s => s.GPA);

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }


    // ==================================================
    // QUERY 12 - REMOVE DUPLICATES (Distinct)
    // Goal: Find all unique departments.
    // ==================================================

    public List<string> RemoveDuplicates()
    {
        return students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }


    // ==================================================
    // QUERY 13 - INNER JOIN
    // Goal: Match students with course enrollments.
    // ==================================================

    public List<StudentCourse> InnerJoin()
    {
        return students.Join(
            enrollments,

            student => student.Id,

            enrollment => enrollment.StudentId,

            (student, enrollment) =>
                new StudentCourse(
                    student.Name,
                    enrollment.CourseName
                )
        ).ToList();
    }


    // ==================================================
    // QUERY 14 - GROUPING DATA (GroupBy)
    // Goal: Group students by department and calculate
    // student count and average GPA.
    // ==================================================

    public List<DepartmentSummary> GroupingData()
    {
        return students
            .GroupBy(s => s.Department)
            .Select(g => new DepartmentSummary(
                g.Key,
                g.Count(),
                Math.Round(g.Average(s => s.GPA), 2)
            ))
            .ToList();
    }


    // ==================================================
    // QUERY 15 - FLATTENING NESTED COLLECTIONS
    // (SelectMany)
    // Goal: Combine all skills into one unique list.
    // ==================================================

    public List<string> FlatteningNestedCollections()
    {
        var studentSkills =
            new List<(string Name, List<string> Skills)>
            {
                ("Aarav", new List<string>
                {
                    "C#", "SQL"
                }),

                ("Priya", new List<string>
                {
                    "Python", "C#", "Docker"
                })
            };

        return studentSkills
            .SelectMany(s => s.Skills)
            .Distinct()
            .ToList();
    }
}
