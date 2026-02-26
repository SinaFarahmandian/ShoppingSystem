namespace W10_CW1.Logging;

public class FileLogger : ILogger
{
    private string _logPath = "Log.txt";
    public void Log(string message)
    {
        Write("Log", message/*, ConsoleColor.Green*/);
        
    }
    

    public void LogWarning(string message)
    {
        throw new NotImplementedException();
    }
    
    public void LogError(string message)
    {
        throw new NotImplementedException();
    
    }
    
    private void Write(string prefix, string message/*,  ConsoleColor color*/)
    {
        
        string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{prefix}] {message}";
        //Console.ForegroundColor = color;
        //Console.WriteLine(log);
        File.AppendAllText(_logPath, log + "\n");
        //Console.ResetColor();
    }
}