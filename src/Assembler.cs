using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

internal static class Assembler
{
    private const uint MaxOffset = 127;

    /// <summary>Упаковывает поля команды, начиная с младшего байта.</summary>
    public static byte[] Encode(Instruction command)
    {
        int size = Instruction.GetSize(command.A);
        ulong bits = ((ulong)command.B.GetValueOrDefault() << Instruction.OpcodeBits) | (uint)command.A;
        byte[] bytes = new byte[size];
        for (int i = 0; i < size; i++)
        {
            bytes[i] = (byte)(bits & 0xFF);
            bits >>= 8;
        }
        return bytes;
    }

    /// <summary>Читает YAML-список команд в порядке записи.</summary>
    public static List<Instruction> Assemble(string path)
    {
        List<Instruction> program = new List<Instruction>();
        int lineNumber = 0;
        foreach (string source in File.ReadLines(path))
        {
            lineNumber++;
            string line = RemoveComment(source).TrimEnd();
            if (line.Length == 0)
                continue;
            try
            {
                program.Add(ParseLine(line));
            }
            catch (FormatException error)
            {
                throw new FormatException("Строка " + lineNumber + ". " + error.Message);
            }
        }
        return program;
    }

    private static string RemoveComment(string line)
    {
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '#' && (i == 0 || char.IsWhiteSpace(line[i - 1])))
                return line.Substring(0, i);
        }
        return line;
    }

    private static Instruction ParseLine(string line)
    {
        if (!line.StartsWith("- ", StringComparison.Ordinal))
            throw new FormatException("Ожидается элемент YAML-списка с префиксом «- ».");
        string[] words = line.Substring(2).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        switch (words[0])
        {
            case "LOAD":
                return ParseOperand(Instruction.Load, words, uint.MaxValue);
            case "READ":
                if (words.Length != 1)
                    throw new FormatException("READ не принимает операнд.");
                return new Instruction(Instruction.Read, null);
            case "WRITE":
                return ParseOperand(Instruction.Write, words, uint.MaxValue);
            case "OR":
                return ParseOperand(Instruction.Or, words, MaxOffset);
            default:
                throw new FormatException("Неизвестная команда " + words[0] + ".");
        }
    }

    private static Instruction ParseOperand(int opcode, string[] words, uint maximum)
    {
        const int maxCommandLength = 2;
        uint value;
        if (words.Length != maxCommandLength)
            throw new FormatException(words[0] + " принимает один операнд.");
        if (!uint.TryParse(words[1], NumberStyles.None, CultureInfo.InvariantCulture, out value) || value > maximum)
            throw new FormatException("Ожидается целое число от 0 до " + maximum + ".");
        return new Instruction(opcode, value);
    }
}
