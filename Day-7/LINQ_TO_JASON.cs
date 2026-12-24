#:property PublishAot=false

using System.Linq;
using System.Text.Json.Nodes;

public class Program
{
    static void Main()
    {
        var jsonService = new JsonService();
        var results = jsonService.GetTopCsStudentFromJson();
    }
}

public class JsonService
{
    private readonly JsonArray students;

    public JsonService()
    {
        students = GetJsonData();
    }

    JsonArray GetJsonData()
    {
        string jsonData = """
                [
                    { "Name": "Aarav", "Dept": "CS",  "GPA": 8.9 },
                    { "Name": "Priya", "Dept": "CS",  "GPA": 9.4 },
                    { "Name": "Rohan", "Dept": "ECE", "GPA": 7.2 }
                ]
                """;

        return JsonNode.Parse(jsonData)!.AsArray();
    }

    public List<string> GetTopCsStudentFromJson()
    {
       return [.. students
                .Where(j => j!["Dept"]!.GetValue<string>() == "CS" && j["GPA"]!.GetValue<double>() > 8.5)
                .OrderByDescending(j => j!["GPA"]!.GetValue<double>())
                .Select(j => j!["Name"]!.GetValue<string>())];
    }
}







