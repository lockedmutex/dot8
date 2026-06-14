using dot8.IO;

namespace dot8;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.WriteLine("Usage: dot8 <path/to/rom>");
            return;
        }

        try
        {
            Emulator.Run(args[0]);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
            Console.WriteLine(e.StackTrace);
        }
    }
}