namespace PiounitAdventure;

public class Debug
{
    private Queue<DisplayEntity> _texts = new();
    
    public static Debug Instance = new();

    public static void Update()
    {
        if (Instance._texts.Count < 1) return;
        if (!Instance._texts.Peek().Displayed)
        {
            DisplayEntity entity = Instance._texts.Dequeue();
            entity.Destroy(true);
            GameManager.Instance.UnregisterEntity(entity);
        }
    }

    public static void Log(string message, int duration = 2, Color? color = null)
    {
#if DEBUG
        DisplayEntity entity = new DisplayEntity(new Vector2(0, Instance._texts.Count));
        entity.ForegroundColor = color ?? new(180, 180, 180);
        entity.DisplayForDelay(message, duration);
        Instance._texts.Enqueue(entity);
        GameManager.Instance.RegisterEntity(entity);
#endif
    }
    
    public static void Warning(string message)
    {
        Log(message, 2, new(255, 223, 32));
    }
    
    public static void Error(string message)
    {
        Log(message, 2, new(255, 0, 0));
    }
    
}