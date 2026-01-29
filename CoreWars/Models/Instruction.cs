namespace CoreWars.Models;

/// <summary>
/// Represents a Redcode instruction opcode
/// </summary>
public enum OpCode
{
    DAT,  // Data (kills the process)
    MOV,  // Move
    ADD,  // Add
    SUB,  // Subtract
    MUL,  // Multiply
    DIV,  // Divide
    MOD,  // Modulo
    JMP,  // Jump
    JMZ,  // Jump if zero
    JMN,  // Jump if not zero
    DJN,  // Decrement and jump if not zero
    CMP,  // Compare (SKip if equal)
    SLT,  // Skip if less than
    SPL,  // Split (fork process)
    NOP   // No operation
}

/// <summary>
/// Represents addressing mode for Redcode
/// </summary>
public enum AddressingMode
{
    Immediate,    // #  - The number itself
    Direct,       // $  - Direct address
    Indirect,     // @  - Indirect address
    Decrement     // <  - Predecrement indirect
}

/// <summary>
/// Represents a single Redcode instruction
/// </summary>
public class Instruction
{
    public OpCode OpCode { get; set; }
    public AddressingMode AMode { get; set; }
    public int AValue { get; set; }
    public AddressingMode BMode { get; set; }
    public int BValue { get; set; }
    public int Owner { get; set; } // Which warrior owns this instruction

    public Instruction()
    {
        OpCode = OpCode.DAT;
        AMode = AddressingMode.Direct;
        AValue = 0;
        BMode = AddressingMode.Direct;
        BValue = 0;
        Owner = -1;
    }

    public Instruction(OpCode opCode, AddressingMode aMode, int aValue, AddressingMode bMode, int bValue)
    {
        OpCode = opCode;
        AMode = aMode;
        AValue = aValue;
        BMode = bMode;
        BValue = bValue;
        Owner = -1;
    }

    public Instruction Clone()
    {
        return new Instruction
        {
            OpCode = OpCode,
            AMode = AMode,
            AValue = AValue,
            BMode = BMode,
            BValue = BValue,
            Owner = Owner
        };
    }

    public override string ToString()
    {
        string aPrefix = AMode switch
        {
            AddressingMode.Immediate => "#",
            AddressingMode.Direct => "$",
            AddressingMode.Indirect => "@",
            AddressingMode.Decrement => "<",
            _ => ""
        };

        string bPrefix = BMode switch
        {
            AddressingMode.Immediate => "#",
            AddressingMode.Direct => "$",
            AddressingMode.Indirect => "@",
            AddressingMode.Decrement => "<",
            _ => ""
        };

        return $"{OpCode} {aPrefix}{AValue}, {bPrefix}{BValue}";
    }
}
