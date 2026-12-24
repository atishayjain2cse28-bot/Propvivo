#:package Microsoft.EntityFrameworkCore.Sqlite@11.0.1
#:property PublishAot=false

// Prerequisites
// Sqlite engine : https://www.sqlite.org/
// NuGet package:  Microsoft.EntityFrameworkCore.Sqlite
// dotnet nuget config paths
// %appdata% (type in run to find the NuGet.config file)
// dotnet restore linqtodatabase.cs
/* 
<packageSourceMapping>
    ...
	<packageSource key="nuget.org">
		<package pattern="*" />		
    </packageSource>
</packageSourceMapping>
*/

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
public class Program
{
    static void Main()
    { 
        LinqToDatabaseService linqToDatabaseService = new LinqToDatabaseService();
        linqToDatabaseService.CreateDatabaseIfNotExistAndPopulateData();
        var results = linqToDatabaseService.ExecuteLinqToDatabaseQuery();

    }
}


public class StudentEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Dept { get; set; } = "";
    public double GPA { get; set; }
}

public class SchoolContext : DbContext
{
    public DbSet<StudentEntity> Students => Set<StudentEntity>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=school.db");
}

public class LinqToDatabaseService()
{
    public void CreateDatabaseIfNotExistAndPopulateData()
    {
        using (var db = new SchoolContext())
        {
            db.Database.EnsureCreated();

            if (!db.Students.Any())
            {
                db.Students.AddRange(
                    new StudentEntity { Name = "Aarav", Dept = "CS", GPA = 8.9 },
                    new StudentEntity { Name = "Priya", Dept = "CS", GPA = 9.4 },
                    new StudentEntity { Name = "Rohan", Dept = "ECE", GPA = 7.2 }
                );
                db.SaveChanges();
            }
        }
    }

    public List<string> ExecuteLinqToDatabaseQuery()
    {
        using var db = new SchoolContext();
        // EF Core translates this LINQ pipeline into a SQLite SELECT query
        return db.Students
                .Where(s => s.Dept == "CS" && s.GPA > 8.5)
                .OrderByDescending(s => s.GPA)
                .Select(s => s.Name)
                .ToList();
    }
}