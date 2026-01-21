namespace ConsoleApp14.Tasks;


public class LogProcessor
{
    public static void ExtractErrors(string logFilePath, string errorFilePath)
    {
        using (StreamReader reader = new StreamReader(logFilePath))
        using (StreamWriter writer = new StreamWriter(errorFilePath))
        {
            string line;
            
            while ((line = reader.ReadLine()) != null)
            {
                if (line.StartsWith("[ERROR]"))
                {
                    writer.WriteLine(line);
                }
            }
        }

        Console.WriteLine("Errors extracted successfully!");
    }
}
