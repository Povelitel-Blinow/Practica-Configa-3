using System;
using System.Collections.Generic;
using System.IO;

internal static class Program
{
    private static int Main(string[] args)
    {
        const int requiredPaths = 2;
        bool test = args.Length == requiredPaths + 1 && args[requiredPaths] == "--test";
        if ((args.Length != requiredPaths && !test) ||
            string.IsNullOrWhiteSpace(args[0]) || string.IsNullOrWhiteSpace(args[1]))
        {
            Console.Error.WriteLine("Использование: run.bat исходник.yaml результат.bin [--test]");
            return 1;
        }
        try
        {
            List<Instruction> program = Assembler.Assemble(args[0]);
            if (test)
            {
                foreach (Instruction command in program)
                    Console.WriteLine(command);
            }
            return 0;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                      error is FormatException || error is ArgumentException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
