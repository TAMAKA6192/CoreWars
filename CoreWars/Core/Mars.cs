namespace CoreWars.Core;

using CoreWars.Models;

/// <summary>
/// MARS (Memory Array Redcode Simulator) - The virtual machine that executes Redcode
/// </summary>
public class Mars {
    private readonly Instruction[] _memory;
    private readonly List<Queue<int>> _processQueues;

    public int MemorySize { get; }
    public IReadOnlyList<Instruction> Memory => _memory;
    public int CurrentCycle { get; private set; }

    public event EventHandler<MarsEventArgs>? InstructionExecuted;
    public event EventHandler<WarriorDeathEventArgs>? WarriorDied;

    public Mars(int memorySize = 8000) {
        MemorySize = memorySize;
        _memory = new Instruction[memorySize];
        _processQueues = [];
        CurrentCycle = 0;

        // Initialize memory with DAT 0, 0
        for (var i = 0; i < memorySize; i++) {
            _memory[i] = new Instruction();
        }
    }

    /// <summary>
    /// Load a warrior into memory at the specified position
    /// </summary>
    public void LoadWarrior(Warrior warrior, int startPosition) {
        if (warrior.Program.Count == 0) {
            return;
        }

        var warriorId = _processQueues.Count;
        _processQueues.Add(new Queue<int>());

        // Load warrior's instructions into memory
        for (var i = 0; i < warrior.Program.Count; i++) {
            var pos = (startPosition + i) % MemorySize;
            _memory[pos] = warrior.Program[i].Clone();
            _memory[pos].Owner = warriorId;
        }

        // Add initial process counter
        _processQueues[warriorId].Enqueue(startPosition);
    }

    /// <summary>
    /// Execute one cycle of the simulation
    /// </summary>
    public bool ExecuteCycle() {
        CurrentCycle++;

        for (var warriorId = 0; warriorId < _processQueues.Count; warriorId++) {
            if (_processQueues[warriorId].Count == 0) {
                continue;
            }

            var pc = _processQueues[warriorId].Dequeue();
            var nextPc = ExecuteInstruction(pc, warriorId);

            InstructionExecuted?.Invoke(this, new MarsEventArgs(pc, warriorId));

            if (nextPc >= 0) {
                _processQueues[warriorId].Enqueue(nextPc);
            } else {
                // Process died
                if (_processQueues[warriorId].Count == 0) {
                    WarriorDied?.Invoke(this, new WarriorDeathEventArgs(warriorId));
                }
            }
        }

        return GetAliveWarriorCount() > 1;
    }

    /// <summary>
    /// Execute a single instruction
    /// </summary>
    private int ExecuteInstruction(int pc, int warriorId) {
        Instruction inst = _memory[Normalize(pc)];
        var aAddr = ResolveAddress(pc, inst.AMode, inst.AValue);
        var bAddr = ResolveAddress(pc, inst.BMode, inst.BValue);

        var nextPc = (pc + 1) % MemorySize;

        switch (inst.OpCode) {
        case OpCode.DAT:
            return -1; // Process dies

        case OpCode.MOV:
            _memory[bAddr] = _memory[aAddr].Clone();
            _memory[bAddr].Owner = warriorId;
            break;

        case OpCode.ADD:
            _memory[bAddr].BValue = (_memory[bAddr].BValue + _memory[aAddr].BValue) % MemorySize;
            break;

        case OpCode.SUB:
            _memory[bAddr].BValue = (_memory[bAddr].BValue - _memory[aAddr].BValue + MemorySize) % MemorySize;
            break;

        case OpCode.MUL:
            _memory[bAddr].BValue = _memory[bAddr].BValue * _memory[aAddr].BValue % MemorySize;
            break;

        case OpCode.DIV:
            if (_memory[aAddr].BValue != 0) {
                _memory[bAddr].BValue = _memory[bAddr].BValue / _memory[aAddr].BValue;
            } else {
                return -1; // Division by zero kills process
            }

            break;

        case OpCode.MOD:
            if (_memory[aAddr].BValue != 0) {
                _memory[bAddr].BValue = _memory[bAddr].BValue % _memory[aAddr].BValue;
            } else {
                return -1; // Modulo by zero kills process
            }

            break;

        case OpCode.JMP:
            nextPc = aAddr;
            break;

        case OpCode.JMZ:
            if (_memory[bAddr].BValue == 0) {
                nextPc = aAddr;
            }

            break;

        case OpCode.JMN:
            if (_memory[bAddr].BValue != 0) {
                nextPc = aAddr;
            }

            break;

        case OpCode.DJN:
            _memory[bAddr].BValue = (_memory[bAddr].BValue - 1 + MemorySize) % MemorySize;
            if (_memory[bAddr].BValue != 0) {
                nextPc = aAddr;
            }

            break;

        case OpCode.CMP:
            if (_memory[aAddr].BValue != _memory[bAddr].BValue) {
                nextPc = (pc + 2) % MemorySize;
            }

            break;

        case OpCode.SLT:
            if (_memory[aAddr].BValue < _memory[bAddr].BValue) {
                nextPc = (pc + 2) % MemorySize;
            }

            break;

        case OpCode.SPL:
            _processQueues[warriorId].Enqueue(aAddr); // Fork new process
            break;

        case OpCode.NOP:
            // Do nothing
            break;
        }

        return nextPc;
    }

    /// <summary>
    /// Resolve address based on addressing mode
    /// </summary>
    private int ResolveAddress(int pc, AddressingMode mode, int value) {
        switch (mode) {
        case AddressingMode.Immediate:
            return pc;
        case AddressingMode.Direct:
            return Normalize(pc + value);
        case AddressingMode.Indirect:
            return Normalize(pc + value + _memory[Normalize(pc + value)].BValue);
        case AddressingMode.Decrement:
            var addr = Normalize(pc + value);
            _memory[addr].BValue = (_memory[addr].BValue - 1 + MemorySize) % MemorySize;
            return Normalize(addr + _memory[addr].BValue);
        default:
            return Normalize(pc + value);
        }
    }

    private int Normalize(int address) {
        address %= MemorySize;
        return address < 0 ? address + MemorySize : address;
    }

    public int GetAliveWarriorCount() => _processQueues.Count(q => q.Count > 0);

    public List<int> GetAliveWarriors() {
        List<int> alive = [];
        for (var i = 0; i < _processQueues.Count; i++) {
            if (_processQueues[i].Count > 0) {
                alive.Add(i);
            }
        }

        return alive;
    }
}

public class MarsEventArgs(int pc, int warriorId) : EventArgs {
    public int ProgramCounter { get; } = pc;
    public int WarriorId { get; } = warriorId;
}

public class WarriorDeathEventArgs(int warriorId) : EventArgs {
    public int WarriorId { get; } = warriorId;
}
