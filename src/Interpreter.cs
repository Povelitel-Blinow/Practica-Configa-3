using System;
using System.Collections.Generic;
using System.IO;

internal class Interpreter
{
    private readonly Stack<uint> _stack = new Stack<uint>();
    private readonly Dictionary<uint, uint> _memory = new Dictionary<uint, uint>();

    /// <summary>Декодирует и выполняет команды до конца двоичного файла.</summary>
    public void Run(byte[] code)
    {
        int position = 0;
        while (position < code.Length)
        {
            Instruction command = Decode(code, ref position);
            Execute(command);
        }
    }

    private static Instruction Decode(byte[] code, ref int position)
    {
        const int opcodeMask = (1 << Instruction.OpcodeBits) - 1;
        int opcode = code[position] & opcodeMask;
        int size = Instruction.GetSize(opcode);
        if (code.Length - position < size)
            throw new FormatException("Неполная команда по смещению " + position);
        ulong bits = 0;
        for (int i = size - 1; i >= 0; i--)
            bits = (bits << 8) | code[position + i];
        position += size;
        if (opcode == Instruction.Read)
            return new Instruction(opcode, null);
        return new Instruction(opcode, (uint)(bits >> Instruction.OpcodeBits));
    }

    private void Execute(Instruction command)
    {
        switch (command.A)
        {
            case Instruction.Load:
                _stack.Push(command.B.Value);
                break;
            case Instruction.Read:
                _stack.Push(ReadMemory(Pop()));
                break;
            case Instruction.Write:
                _memory[command.B.Value] = Pop();
                break;
            case Instruction.Or:
                uint address = Pop();
                uint offset = command.B.Value;
                if (offset > uint.MaxValue - address)
                    throw new FormatException("Адрес со смещением выходит за пределы памяти.");
                uint operand = ReadMemory(address + offset);
                _stack.Push(operand | Pop());
                break;
        }
    }

    private uint Pop()
    {
        if (_stack.Count == 0)
            throw new FormatException("Для выполнения команды требуется значение на стеке.");
        return _stack.Pop();
    }

    private uint ReadMemory(uint address)
    {
        uint value;
        _memory.TryGetValue(address, out value);
        return value;
    }

    /// <summary>Записывает ячейки памяти от первого адреса до последнего включительно.</summary>
    public void WriteDump(string path, uint first, uint last)
    {
        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine("address,value");
            for (ulong address = first; address <= last; address++)
                writer.WriteLine(address + "," + ReadMemory((uint)address));
        }
    }
}
