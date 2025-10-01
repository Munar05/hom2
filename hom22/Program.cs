using System;
using System.Linq;
class Program
{
    static void Main()
    {
        Console.WriteLine("=== DRY Example ===");
        Logger logger = new Logger();
        logger.Log("error", "File not found");
        logger.Log("warning", "Low disk space");
        logger.Log("info", "Operation completed");

        DatabaseService db = new DatabaseService();
        db.Connect();
        LoggingService logService = new LoggingService();
        logService.Log("Connection success");

        Console.WriteLine("\n=== KISS Example ===");
        NumberProcessor processor = new NumberProcessor();
        processor.ProcessNumbers(new int[] { 1, -2, 3, 0, 5 });
        processor.PrintPositiveNumbers(new int[] { -5, 0, 4, 8, -1 });

        Divider divider = new Divider();
        Console.WriteLine("10 / 2 = " + divider.Divide(10, 2));
        Console.WriteLine("10 / 0 = " + divider.Divide(10, 0));

        Console.WriteLine("\n=== YAGNI Example ===");
        User user = new User { Name = "Alice", Email = "alice@mail.com" };
        Console.WriteLine($"User: {user.Name}, Email: {user.Email}");

        FileReader reader = new FileReader();
        Console.WriteLine("Reading file example.txt...");
        // (Просто для примера — файл может отсутствовать)
        // Console.WriteLine(reader.ReadFile("example.txt"));

        ReportGenerator report = new ReportGenerator();
        report.GenerateReport("Monthly Sales Report");
    }
}

#region DRY
// ===== DRY (Don't Repeat Yourself) =====
public class Logger
{
    public void Log(string level, string message)
    {
        Console.WriteLine($"{level.ToUpper()}: {message}");
    }
}

public static class Config
{
    public static string ConnectionString =
        "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class DatabaseService
{
    public void Connect()
    {
        Console.WriteLine($"Connecting to: {Config.ConnectionString}");
    }
}

public class LoggingService
{
    public void Log(string message)
    {
        Console.WriteLine($"[{Config.ConnectionString}] {message}");
    }
}
#endregion

#region KISS
// ===== KISS (Keep It Simple, Stupid) =====
public class NumberProcessor
{
    public void ProcessNumbers(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0) return;
        foreach (var number in numbers)
            if (number > 0) Console.WriteLine(number);
    }

    public void PrintPositiveNumbers(int[] numbers)
    {
        foreach (var number in numbers)
            if (number > 0) Console.WriteLine(number);
    }
}

public class Divider
{
    public int Divide(int a, int b)
    {
        if (b == 0) return 0;
        return a / b;
    }
}
#endregion

#region YAGNI
// ===== YAGNI (You Aren’t Gonna Need It) =====
public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class FileReader
{
    public string ReadFile(string filePath)
    {
        return System.IO.File.ReadAllText(filePath);
    }
}

public class ReportGenerator
{
    public void GenerateReport(string content)
    {
        Console.WriteLine("Report: " + content);
    }
}
#endregion
