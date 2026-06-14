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

        Emulator.Run(args[0]);
    }
}