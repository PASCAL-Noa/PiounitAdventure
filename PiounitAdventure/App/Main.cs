using PiounitAdventure;

class Program
{

    public static void Launch()
    {
        GameManager game = new GameManager();
        
        UIManager.Instance.ShowMenu(MenuType.Main);

        AudioManager.Instance.PlaySound(Music.Music2);

        game.Run();
    }
    
    static void Main(string[] args)
    {
        //GameConsole console = new GameConsole();

        while (true)
        {
            Launch();
        }

    }

};