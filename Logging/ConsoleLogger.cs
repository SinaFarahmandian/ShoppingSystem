namespace W10_CW1.Logging;

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Write("Log", message, ConsoleColor.Green);
        
    }
    

    public void LogWarning(string message)
    {
        Write("WarningLog", message, ConsoleColor.Gray);
  
    }

    public void LogError(string message)
    {
        Write("ErrorLog", message, ConsoleColor.Red);
  
    }
    
    private void Write(string prefix, string message,  ConsoleColor color)
    {
        
        string log = $"{prefix}: {message}";
        Console.ForegroundColor = color;
        Console.WriteLine(log);
        Console.ResetColor();
    }
}