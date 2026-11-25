internal class Instruction
{
    public const int Load = 5;
    public const int Read = 3;
    public const int Write = 4;
    public const int Or = 7;
    public const int OpcodeBits = 3;

    public static int GetSize(int opcode)
    {
        switch (opcode)
        {
            case Load:
            case Write:
                return 5;
            case Read:
                return 1;
            case Or:
                return 2;
            default:
                throw new System.FormatException("Неизвестный код операции: " + opcode);
        }
    }

    public readonly int A;
    public readonly uint? B;

    public Instruction(int opcode, uint? operand)
    {
        A = opcode;
        B = operand;
    }

    public override string ToString()
    {
        if (B.HasValue)
            return "A=" + A + ", B=" + B.Value;
        return "A=" + A;
    }
}
