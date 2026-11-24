internal class Instruction
{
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
