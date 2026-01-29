using CoreWars.Models;

namespace CoreWars.Core;

/// <summary>
/// Represents a warrior program in Core War
/// </summary>
public class Warrior
{
    public string Name { get; set; }
    public string Author { get; set; }
    public List<Instruction> Program { get; set; }

    public Warrior(string name, string author = "Unknown")
    {
        Name = name;
        Author = author;
        Program = [];
    }

    /// <summary>
    /// Add an instruction to the warrior's program
    /// </summary>
    public void AddInstruction(Instruction instruction)
    {
        Program.Add(instruction);
    }

    /// <summary>
    /// Create a simple Dwarf warrior - classic bomber
    /// </summary>
    public static Warrior CreateDwarf()
    {
        var dwarf = new Warrior("Dwarf", "A. K. Dewdney");
        
        // DAT #0, #0 (bomb)
        dwarf.AddInstruction(new Instruction(OpCode.DAT, AddressingMode.Immediate, 0, AddressingMode.Immediate, 0));
        // ADD #5, $3
        dwarf.AddInstruction(new Instruction(OpCode.ADD, AddressingMode.Immediate, 5, AddressingMode.Direct, 3));
        // MOV $-2, @2
        dwarf.AddInstruction(new Instruction(OpCode.MOV, AddressingMode.Direct, -2, AddressingMode.Indirect, 2));
        // JMP $-2
        dwarf.AddInstruction(new Instruction(OpCode.JMP, AddressingMode.Direct, -2, AddressingMode.Direct, 0));
        // DAT #0, #5 (pointer)
        dwarf.AddInstruction(new Instruction(OpCode.DAT, AddressingMode.Immediate, 0, AddressingMode.Immediate, 5));

        return dwarf;
    }

    /// <summary>
    /// Create a simple Imp warrior - moves through memory
    /// </summary>
    public static Warrior CreateImp()
    {
        var imp = new Warrior("Imp", "A. K. Dewdney");
        
        // MOV $0, $1
        imp.AddInstruction(new Instruction(OpCode.MOV, AddressingMode.Direct, 0, AddressingMode.Direct, 1));

        return imp;
    }

    /// <summary>
    /// Create a Mouse warrior - scanner and bomber
    /// </summary>
    public static Warrior CreateMouse()
    {
        var mouse = new Warrior("Mouse", "Classic");
        
        // JMP $2
        mouse.AddInstruction(new Instruction(OpCode.JMP, AddressingMode.Direct, 2, AddressingMode.Direct, 0));
        // DAT #0, #0 (bomb)
        mouse.AddInstruction(new Instruction(OpCode.DAT, AddressingMode.Immediate, 0, AddressingMode.Immediate, 0));
        // MOV $-1, @1
        mouse.AddInstruction(new Instruction(OpCode.MOV, AddressingMode.Direct, -1, AddressingMode.Indirect, 1));
        // ADD #653, $1
        mouse.AddInstruction(new Instruction(OpCode.ADD, AddressingMode.Immediate, 653, AddressingMode.Direct, 1));
        // JMZ $-2, @1
        mouse.AddInstruction(new Instruction(OpCode.JMZ, AddressingMode.Direct, -2, AddressingMode.Indirect, 1));
        // DAT #833, #833 (pointer)
        mouse.AddInstruction(new Instruction(OpCode.DAT, AddressingMode.Immediate, 833, AddressingMode.Immediate, 833));

        return mouse;
    }

    /// <summary>
    /// Create a Gemini warrior - self-replicating
    /// </summary>
    public static Warrior CreateGemini()
    {
        var gemini = new Warrior("Gemini", "Classic");
        
        // MOV $0, $1
        gemini.AddInstruction(new Instruction(OpCode.MOV, AddressingMode.Direct, 0, AddressingMode.Direct, 1));
        // SPL $1
        gemini.AddInstruction(new Instruction(OpCode.SPL, AddressingMode.Direct, 1, AddressingMode.Direct, 0));
        // JMP $-1
        gemini.AddInstruction(new Instruction(OpCode.JMP, AddressingMode.Direct, -1, AddressingMode.Direct, 0));

        return gemini;
    }
}
