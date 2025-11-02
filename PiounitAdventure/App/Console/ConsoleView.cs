namespace PiounitAdventure;

public class ConsoleView
{
    
    private readonly int _width ;
    private readonly int _height;
    
    private Queue<Pixel> _dirtyPixels = new();
    
    private Pixel[,] _pixels;
    public Pixel[,] Pixel
    {
        get => _pixels;
    }

    public ConsoleView(int width, int height)
    {
        _width =  width;
        _height = height;
        _pixels = new Pixel[_height, _width];
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                _pixels[y, x] = new Pixel(y, x);
                _dirtyPixels.Enqueue(_pixels[y, x]);
            }
        }
    }

    public void Reset()
    {
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                Pixel pixel = new Pixel(y, x)
                {
                    IsWalkable = false,
                    ForegroundColor = new(0, 0, 0),
                    BackgroundColor = new(0, 0, 0),
                    Data = ' '
                };
                pixel.IsDirty = true;
                MakeUpdate(ref pixel);
            }
        }
    }

    public void MakeUpdate(ref Pixel pixel)
    {
        if (pixel.IsDirty)
            _dirtyPixels.Enqueue(pixel);
    }

    public void Draw()
    {
        while (_dirtyPixels.Count > 0)
        { 
            _dirtyPixels.Dequeue().Draw();
        }
    }

    public void RedrawAll()
    {
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            { 
                _pixels[y, x].Draw();
            }
        }
    }
    
}