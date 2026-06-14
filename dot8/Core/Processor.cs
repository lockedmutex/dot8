namespace dot8.Core;

public static class Constants
{
    // Processor State:
    public const nuint RamSize = 4096;
    public const nuint NumRegs = 16;
    public const int StackSize = 16;

    // System State:
    public const nuint ScreenWidth = 64;
    public const nuint ScreenHeight = 32;

    public const nuint NumKeys = 16;

    // Initial Values:
    public const ushort ExecStartAddress = 0x200;

    //FontSet:
    public const nuint FontSetSize = 80;
    public static readonly byte[] FontSet =
    [
        0xF0, 0x90, 0x90, 0x90, 0xF0, // 0
        0x20, 0x60, 0x20, 0x20, 0x70, // 1
        0xF0, 0x10, 0xF0, 0x80, 0xF0, // 2
        0xF0, 0x10, 0xF0, 0x10, 0xF0, // 3
        0x90, 0x90, 0xF0, 0x10, 0x10, // 4
        0xF0, 0x80, 0xF0, 0x10, 0xF0, // 5
        0xF0, 0x80, 0xF0, 0x90, 0xF0, // 6
        0xF0, 0x10, 0x20, 0x40, 0x40, // 7
        0xF0, 0x90, 0xF0, 0x90, 0xF0, // 8
        0xF0, 0x90, 0xF0, 0x10, 0xF0, // 9
        0xF0, 0x90, 0xF0, 0x90, 0x90, // A
        0xE0, 0x90, 0xE0, 0x90, 0xE0, // B
        0xF0, 0x80, 0x80, 0x80, 0xF0, // C
        0xE0, 0x90, 0x90, 0x90, 0xE0, // D
        0xF0, 0x80, 0xF0, 0x80, 0xF0, // E
        0xF0, 0x80, 0xF0, 0x80, 0x80  // F
    ];
}

public struct Processor
{
    // Define System Registers/Counters, Stack and the Ram:
    private ushort ProgramCounter;
    private byte[] VReg; // 16 Vregisters
    private ushort IReg;
    private byte DelayTimer;
    private byte SoundTimer;
    private ushort StackPointer => (ushort)ProcessorStack.Count;
    private Stack<ushort> ProcessorStack;
    private byte[] Ram;

    // Define the I/O Memory/State:
    private bool[] Screen;
    private bool[] Keys;

    public Processor()
    {
        // Initialise the Processor Registers, Stack and RAM:
        ProgramCounter = Constants.ExecStartAddress;
        VReg = new byte[Constants.NumRegs];
        ProcessorStack = new Stack<ushort>(Constants.StackSize);
        Ram = new byte[Constants.RamSize];

        // Initialise the System/(I/O) state:
        Screen = new bool[Constants.ScreenWidth * Constants.ScreenHeight];
        Keys = new bool[Constants.NumKeys];

        // Load FontSet into Ram:
        Array.Copy(Constants.FontSet, Ram, (int)Constants.FontSetSize);
    }

    // Processor Methods:
    public void Reset()
    {
        ProgramCounter = Constants.ExecStartAddress;
        IReg = 0;
        DelayTimer = 0;
        SoundTimer = 0;

        Array.Clear(VReg);
        ProcessorStack.Clear();
        Array.Clear(Ram);
        Array.Clear(Screen);
        Array.Clear(Keys);

        Array.Copy(Constants.FontSet, Ram, (int)Constants.FontSetSize);
    }

    public void Tick()
    {
        // Fetch
        var OpCode = Fetch();
        
        // Decode and Execute:
        Execute(OpCode);
    }

    private ushort Fetch()
    {
        ushort HigherByte = (ushort)(Ram[ProgramCounter] << 8);
        ushort LowerByte = Ram[ProgramCounter + 1];
        ushort OpCode = (ushort)(HigherByte | LowerByte);
        ProgramCounter += 2;
        return OpCode;
    }

    private void Execute(ushort OpCode)
    {
        int OpDigit1 = (OpCode & 0xF000) >> 12;
        int OpDigit2 = (OpCode & 0x0F00) >> 8;
        int OpDigit3 = (OpCode & 0x00F0) >> 4;
        int OpDigit4 = OpCode & 0x000F;

        switch (OpDigit1, OpDigit2, OpDigit3, OpDigit4)
        {
            case (0, 0, 0, 0): // NOP(0000)
                return;
            
            case (0, 0, 0xE, 0): //CLS(00E0)
                Array.Clear(Screen);
                return;

            case (0, 0, 0xE, 0xE): // RET(00EE)
                ProgramCounter = StackPop();
                return;

            case (1, _, _, _): // JMP(1NNN)
                ProgramCounter = (ushort)(OpCode & 0x0FFF);
                return;

            case (2, _, _, _): // CALL(2NNN)
                StackPush(ProgramCounter);
                ProgramCounter = (ushort)(OpCode & 0x0FFF);
                return;

            case (3, _, _, _): // SKIP(3XNN) if VX == NN
                if (VReg[OpDigit2] == (OpCode & 0x00FF))
                {
                    ProgramCounter += 2;
                }
                return;

            case (4, _, _, _): // SKIP(4XNN) if VX != NN
                if (VReg[OpDigit2] != (OpCode & 0x00FF))
                {
                    ProgramCounter += 2;
                }
                return;

            case (5, _, _, 0): // SKIP(5XY0) if VX == VY
                if (VReg[OpDigit2] == VReg[OpDigit3])
                {
                    ProgramCounter += 2;
                }
                return;

            case (6, _, _, _): // SET(6XNN) VX = NN
                VReg[OpDigit2] = (byte)(OpCode & 0x00FF);
                return;

            case (7, _, _, _): // ADD(7XNN) VX += NN
                VReg[OpDigit2] += (byte)(OpCode & 0x00FF);
                return;

            case (8, _, _, 0): // SET(8XY0) VX = VY
                VReg[OpDigit2] = VReg[OpDigit3];
                return;

            case (8, _, _, 1): // OR(8XY1) VX |= VY
                VReg[OpDigit2] |= VReg[OpDigit3];
                return;

            case (8, _, _, 2): // AND(8XY2) VX &= VY
                VReg[OpDigit2] &= VReg[OpDigit3];
                return;

            case (8, _, _, 3): // XOR(8XY3) VX ^= VY
                VReg[OpDigit2] ^= VReg[OpDigit3];
                return;

            case (8, _, _, 4): // ADD(8XY4) VX += VY
                int sum = VReg[OpDigit2] + VReg[OpDigit3];
                VReg[OpDigit2] = (byte)(sum & 0xFF);
                VReg[0xF] = (byte)(sum > 0xFF ? 1 : 0);
                return;

            case (8, _, _, 5): // SUB(8XY5) VX -= VY
                int diff = VReg[OpDigit2] - VReg[OpDigit3];
                VReg[OpDigit2] = (byte)(diff & 0xFF);
                VReg[0xF] = (byte)(diff < 0 ? 0 : 1);
                return;

            case (8, _, _, 6): // SHR(8XY6) VX >>= 1
                VReg[0xF] = (byte)(VReg[OpDigit2] & 1);
                VReg[OpDigit2] >>= 1;
                return;

            case (8, _, _, 7): // SUBN(8XY7) VX = VY - VX
                int diffN = VReg[OpDigit3] - VReg[OpDigit2];
                VReg[OpDigit2] = (byte)(diffN & 0xFF);
                VReg[0xF] = (byte)(diffN < 0 ? 0 : 1);
                return;

            case (8, _, _, 0xE): // SHL(8XYE) VX <<= 1
                VReg[0xF] = (byte)((VReg[OpDigit2] >> 7) & 1);
                VReg[OpDigit2] <<= 1;
                return;

            case (9, _, _, 0): // SKIP(9XY0) if VX != VY
                if (VReg[OpDigit2] != VReg[OpDigit3])
                {
                    ProgramCounter += 2;
                }
                return;

            case (0xA, _, _, _): // SET(ANNN) I = NNN
                IReg = (ushort)(OpCode & 0x0FFF);
                return;

            case (0xB, _, _, _): // JMP(BNNN) V0 + NNN
                ProgramCounter = (ushort)(VReg[0] + (OpCode & 0x0FFF));
                return;

            case (0xC, _, _, _): // RND(CXNN) VX = rand() & NN
                VReg[OpDigit2] = (byte)(Random.Shared.NextInt64(0, 256) & (OpCode & 0x00FF));
                return;

            case (0xD, _, _, _): // DRAW(DXYN)
                ushort xCoord = VReg[OpDigit2];
                ushort yCoord = VReg[OpDigit3];
                int numRows = OpDigit4;
                bool flipped = false;

                for (int yLine = 0; yLine < numRows; yLine++)
                {
                    ushort addr = (ushort)(IReg + yLine);
                    byte pixels = Ram[addr];

                    for (int xLine = 0; xLine < 8; xLine++)
                    {
                        if ((pixels & (0b10000000 >> xLine)) != 0)
                        {
                            int x = (xCoord + xLine) % (int)Constants.ScreenWidth;
                            int y = (yCoord + yLine) % (int)Constants.ScreenHeight;
                            int idx = x + (int)Constants.ScreenWidth * y;

                            flipped |= Screen[idx];
                            Screen[idx] ^= true;
                        }
                    }
                }

                VReg[0xF] = (byte)(flipped ? 1 : 0);
                return;

            case (0xE, _, 9, 0xE): // SKIP(EX9E) if Key VX Pressed
                if (Keys[VReg[OpDigit2]])
                {
                    ProgramCounter += 2;
                }
                return;

            case (0xE, _, 0xA, 1): // SKIP(EXA1) if Key VX Not Pressed
                if (!Keys[VReg[OpDigit2]])
                {
                    ProgramCounter += 2;
                }
                return;

            case (0xF, _, 0, 7): // SET(FX07) VX = DT
                VReg[OpDigit2] = DelayTimer;
                return;

            case (0xF, _, 0, 0xA): // WAIT(FX0A) for Key Press
                bool pressed = false;
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i])
                    {
                        VReg[OpDigit2] = (byte)i;
                        pressed = true;
                        break;
                    }
                }
                if (!pressed)
                {
                    ProgramCounter -= 2; // Redo opcode
                }
                return;

            case (0xF, _, 1, 5): // SET(FX15) DT = VX
                DelayTimer = VReg[OpDigit2];
                return;

            case (0xF, _, 1, 8): // SET(FX18) ST = VX
                SoundTimer = VReg[OpDigit2];
                return;

            case (0xF, _, 1, 0xE): // ADD(FX1E) I += VX
                IReg += VReg[OpDigit2];
                return;

            case (0xF, _, 2, 9): // SET(FX29) I = Font Address of VX
                IReg = (ushort)(VReg[OpDigit2] * 5);
                return;

            case (0xF, _, 3, 3): // BCD(FX33) Store BCD of VX at I
                float vx = VReg[OpDigit2];
                Ram[IReg]     = (byte)Math.Floor(vx / 100.0f);
                Ram[IReg + 1] = (byte)(Math.Floor(vx / 10.0f) % 10.0f);
                Ram[IReg + 2] = (byte)(vx % 10.0f);
                return;

            case (0xF, _, 5, 5): // STORE(FX55) V0 to VX into RAM at I
                for (int i = 0; i <= OpDigit2; i++)
                {
                    Ram[IReg + i] = VReg[i];
                }
                return;

            case (0xF, _, 6, 5): // LOAD(FX65) RAM at I into V0 to VX
                for (int i = 0; i <= OpDigit2; i++)
                {
                    VReg[i] = Ram[IReg + i];
                }
                return;

            default:
                throw new InvalidOperationException($"Unimplemented or Invalid OpCode: {OpCode:X4}");
        }
    }

    public event Action? OnBeep;

    public void TickTimers()
    {
        if (DelayTimer > 0) DelayTimer--;

        if (SoundTimer > 0)
        {
            if (SoundTimer == 1)
                OnBeep?.Invoke();
            SoundTimer--;
        }
    }

    // Stack Methods:
    public void StackPush(ushort value)
    {
        if (StackPointer >= Constants.StackSize)
        {
            throw new InvalidOperationException("Stack Overflow! The stack of the Chip8 Processor has overflowed beyound its capacity of 16.");
        }

        ProcessorStack.Push(value);
    }

    public ushort StackPop()
    {
        if (StackPointer == 0)
        {
            throw new InvalidOperationException("Stack Underflow! The stack of the Chip8 Processor is already empty, nothing to pop!");
        }

        return ProcessorStack.Pop();
    }

    // Public Interface:
    public bool[] GetDisplay() => Screen;

    public void KeyPress(int key) => Keys[key] = true;

    public void KeyRelease(int key) => Keys[key] = false;

    public void LoadRom(byte[] rom)
    {
        Array.Copy(rom, 0, Ram, Constants.ExecStartAddress, rom.Length);
    }

}