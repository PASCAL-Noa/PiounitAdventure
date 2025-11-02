using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace PiounitAdventure;

public class GameConsole
{
    public readonly int WindowWidth  = 240;
    public readonly int WindowHeight = 63;

    public ConsoleView Map
    {
        get;
    }

    private Map? _defaultMap;
    
    [DllImport( "kernel32.dll", SetLastError = true )]
    public static extern bool SetConsoleMode( IntPtr hConsoleHandle, int mode );
    [DllImport( "kernel32.dll", SetLastError = true )]
    public static extern bool GetConsoleMode( IntPtr handle, out int mode );
    [DllImport( "kernel32.dll", SetLastError = true )]
    public static extern IntPtr GetStdHandle( int handle );

    public GameConsole()
    {
        Map = new ConsoleView(WindowWidth, WindowHeight);
        var handle = GetStdHandle( -11 );
        int mode;
        GetConsoleMode( handle, out mode );
        SetConsoleMode( handle, mode | 0x4 );
        
        Console.SetBufferSize(WindowWidth, WindowHeight);
        Console.SetWindowSize(WindowWidth, WindowHeight);
        Console.CursorVisible = false;

        _defaultMap = GameManager.Instance.CurrentMap;
    }

    public void Clear()
    {
        Map.Reset();
    }

    public void Draw(int x, int y, char data, bool isUi, Color? f = null, Color? b = null)
    {
        if (x < 0) return;
        if (y < 0) return;
        if (x >= WindowWidth) return;
        if (y >= WindowHeight) return;
        
        UpdatePixel(x, y, ref Map.Pixel[y, x], isUi, data, f, b);
    }
    
    public void Draw(int x, int y, string data, bool isUi, Color? f = null, Color? b = null)
    {
        if (x < 0) return;
        if (y < 0) return;
        if (x >= WindowWidth) return;
        if (y >= WindowHeight) return;
        if (data == null) return;

        for (int i = 0; i < data.Length; i++)
        {
            UpdatePixel(x, y, ref Map.Pixel[y, x + i], isUi, data[i], f, b);
        }
    }

    private void UpdatePixel(int x, int y, ref Pixel pixel, bool isUi, char data, Color? f = null, Color? b = null)
    {
        pixel.Data = data;
        if (f.HasValue) pixel.ForegroundColor = f.Value;
        if (b.HasValue) pixel.BackgroundColor = b.Value;
        else if (!isUi)
        {
            Color? color = _defaultMap?.GetDefaultPixel(x, y);
            if (color.HasValue) pixel.BackgroundColor = new (color.Value.R, color.Value.G, color.Value.B);
        }
        
        Map.MakeUpdate(ref pixel);
    }

    public ref Pixel GetPixel(int x, int y)
    {
        if (x < 0) return ref Map.Pixel[0, 0];
        if (y < 0) return ref Map.Pixel[0, 0];
        if (x >= WindowWidth)  return ref Map.Pixel[0, 0];
        if (y >= WindowHeight) return ref Map.Pixel[0, 0];
        
        return ref Map.Pixel[y, x];
    }
    
    public Pixel? GetPixelData(int x, int y)
    {
        if (x < 0) return null;
        if (y < 0) return null;
        if (x >= WindowWidth) return null;
        if (y >= WindowHeight) return null;
        
        return Map.Pixel[y, x];
    }
    
    public void Display()
    {
        Map.Draw();
        Console.SetCursorPosition(0, 0);
    }
    
}