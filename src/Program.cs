using System;
using System.Collections.Generic;
using System.IO;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length > 0 && args[0] == "--run")
                return RunInterpreter(args);
            return RunAssembler(args);
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                      error is FormatException || error is ArgumentException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static int RunInterpreter(string[] args)
    {
        const int argumentCount = 5;
        uint first;
        uint last;
        if (args.Length != argumentCount || !uint.TryParse(args[3], out first) ||
            !uint.TryParse(args[4], out last) || first > last)
        {
            Console.Error.WriteLine("Использование: run.bat --run программа.bin дамп.csv первый_адрес последний_адрес");
            return 1;
        }
        Interpreter machine = new Interpreter();
        machine.Run(File.ReadAllBytes(args[1]));
        machine.WriteDump(args[2], first, last);
        return 0;
    }

    private static int RunAssembler(string[] args)
    {
        const int requiredPaths = 2;
        bool test = args.Length == requiredPaths + 1 && args[requiredPaths] == "--test";
        if ((args.Length != requiredPaths && !test) ||
            string.IsNullOrWhiteSpace(args[0]) || string.IsNullOrWhiteSpace(args[1]))
        {
            Console.Error.WriteLine("Использование: run.bat исходник.yaml результат.bin [--test]");
            return 1;
        }
        List<Instruction> program = Assembler.Assemble(args[0]);
        long size;
        using (FileStream output = File.Create(args[1]))
        {
            foreach (Instruction command in program)
            {
                byte[] bytes = Assembler.Encode(command);
                output.Write(bytes, 0, bytes.Length);
                if (test)
                    PrintBytes(bytes);
            }
            size = output.Length;
        }
        Console.WriteLine("Size: " + size + " bytes");
        return 0;
    }

    private static void PrintBytes(byte[] bytes)
    {
        string[] values = new string[bytes.Length];
        for (int i = 0; i < bytes.Length; i++)
            values[i] = "0x" + bytes[i].ToString("X2");
        Console.WriteLine(string.Join(", ", values));
    }
}
