using dot8.Core;
using Raylib_cs;

namespace dot8.IO;

public static class Emulator
{
    private const int Scale = 20;
    private const int TicksPerFrame = 10;

    private static readonly int WindowWidth  = (int)Constants.ScreenWidth  * Scale;
    private static readonly int WindowHeight = (int)Constants.ScreenHeight * Scale;

    private static readonly Dictionary<KeyboardKey, int> KeyMap = new()
    {
        { KeyboardKey.One,   0x1 }, { KeyboardKey.Two,   0x2 },
        { KeyboardKey.Three, 0x3 }, { KeyboardKey.Four,  0xC },
        { KeyboardKey.Q,     0x4 }, { KeyboardKey.W,     0x5 },
        { KeyboardKey.E,     0x6 }, { KeyboardKey.R,     0xD },
        { KeyboardKey.A,     0x7 }, { KeyboardKey.S,     0x8 },
        { KeyboardKey.D,     0x9 }, { KeyboardKey.F,     0xE },
        { KeyboardKey.Z,     0xA }, { KeyboardKey.X,     0x0 },
        { KeyboardKey.C,     0xB }, { KeyboardKey.V,     0xF },
    };

    public static void Run(string romPath)
    {
        if (!File.Exists(romPath))
        {
            Console.WriteLine($"Error: ROM file not found: {romPath}");
            return;
        }

        // Init Raylib
        if (Environment.GetEnvironmentVariable("WAYLAND_DISPLAY") != null)
        {
            Raylib.SetConfigFlags(ConfigFlags.UndecoratedWindow); // Wasnt working without this.
        }
        
        Raylib.InitWindow(WindowWidth, WindowHeight, "dot8 - CHIP-8 Emulator");
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(60);

        // Init processor and audio
        var processor = new Processor();
        processor.LoadRom(File.ReadAllBytes(romPath));

        using var audio = new Audio();

        // Wire beep event
        processor.OnBeep += audio.Beep;

        // Main loop
        while (!Raylib.WindowShouldClose())
        {
            HandleInput(processor);

            for (int i = 0; i < TicksPerFrame; i++)
                processor.Tick();

            processor.TickTimers();
            audio.Update();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            DrawScreen(processor.GetDisplay());
            Raylib.EndDrawing();
        }

        processor.OnBeep -= audio.Beep;

        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }

    private static void HandleInput(Processor processor)
    {
        foreach (var (key, chip8Key) in KeyMap)
        {
            if (Raylib.IsKeyPressed(key))   processor.KeyPress(chip8Key);
            if (Raylib.IsKeyReleased(key))  processor.KeyRelease(chip8Key);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Escape))
            Raylib.CloseWindow();
    }

    private static void DrawScreen(bool[] screen)
    {
        for (int i = 0; i < screen.Length; i++)
        {
            if (!screen[i]) continue;

            int x = i % (int)Constants.ScreenWidth;
            int y = i / (int)Constants.ScreenWidth;
            Raylib.DrawRectangle(x * Scale, y * Scale, Scale, Scale, Color.White);
        }
    }
}