//Console.WriteLine("Hello, World!");
//int attendance = 78;
//if (attendance >= 78)
//{
//    Console.WriteLine("Eligible");
//}
//else
//{
//    Console.WriteLine("Not eligible");

//}
//string status = (attendance >= 75) ? "Pass" : "Detained";
//Console.WriteLine("Your Status" +status);

//string name = "Atishay";
//Console.WriteLine($"Hello {name}");

//string name = "22222";
//Console.WriteLine($"Hello {name}");

//string name = "Atishay";
//Console.WriteLine(${name});

//using System.Xml.Linq;

//for (int i = 1; i <= 3; i++)
//{
//    Console.WriteLine($" Attempt{i}");
//}

//int battery = 10;
//while (battery > 0)
//{
//    Console.WriteLine($"Your Battery percentage is {battery}");
//    battery--;
//}

//string[] squads = { "Quantum compilers", "stark Stack", "Binary Marvels", "Vibranium Core" };
//foreach(string squad in squads)
//{
//    Console.WriteLine(squad);
//}

Console.WriteLine("Enter name : ");
string name = Console.ReadLine();

Console.Write("enter Your birth name :");
int.TryParse(Console.ReadLine(), out int birthyear);

Console.WriteLine($"Hi {name} ,you are roughly {2026 - birthyear} as old.");