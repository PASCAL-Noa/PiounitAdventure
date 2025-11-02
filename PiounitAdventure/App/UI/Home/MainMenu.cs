namespace PiounitAdventure
{
    public class MainMenu : UIMenu
    {
        private Sprite _title;
        private Sprite _highlight;
        private Sprite _highlight2;

        public MainMenu() : base(MenuType.Main, "Main Menu", GameManager.Instance.HasSave ? new List<string>() { "New Game", "Load Save", "Leave" } : new List<string>() { "New Game", "Leave" } , UIPosition.Center)
        {
            _title = new Sprite(
                [
                    " _______ _________ _______           _       __________________                                                      ",
                    "(  ____ )\\__   __/(  ___  )|\\     /|( (    /|\\__   __/\\__   __/                                                      ",
                    "| (    )|   ) (   | (   ) || )   ( ||  \\  ( |   ) (      ) (                                                         ",
                    "| (____)|   | |   | |   | || |   | ||   \\ | |   | |      | |                                                         ",
                    "|  _____)   | |   | |   | || |   | || (\\ \\) |   | |      | |                                                         ",
                    "| (         | |   | |   | || |   | || | \\   |   | |      | |                                                         ",
                    "| )      ___) (___| (___) || (___) || )  \\  |___) (___   | |                                                         ",
                    "|/       \\_______/(_______)(_______)|/    )_)\\_______/   )_(                                                         ",
                    "",
                    "                                     _______  ______            _______  _       _________          _______  _______ ",
                    "                                    (  ___  )(  __  \\ |\\     /|(  ____ \\( (    /|\\__   __/|\\     /|(  ____ )(  ____ \\",
                    "                                    | (   ) || (  \\  )| )   ( || (    \\/|  \\  ( |   ) (   | )   ( || (    )|| (    \\/",
                    "                                    | (___) || |   ) || |   | || (__    |   \\ | |   | |   | |   | || (____)|| (__    ",
                    "                                    |  ___  || |   | |( (   ) )|  __)   | (\\ \\) |   | |   | |   | ||     __)|  __)   ",
                    "                                    | (   ) || |   ) | \\ \\_/ / | (      | | \\   |   | |   | |   | || (\\ (   | (      ",
                    "                                    | )   ( || (__/  )  \\   /  | (____/\\| )  \\  |   | |   | (___) || ) \\ \\__| (____/\\",
                    "                                    |/     \\|(______/    \\_/   (_______/|/    )_)   )_(   (_______)|/   \\__/(_______/",
                    "                                                                                                                     ",
                ]
                , new Vector2(60, 5));
            _title.ForegroundColor = new(255, 100, 103);
                
            _highlight = new(
            [
                "███████╗███████╗███████╗███████╗███████╗███████╗███████╗███████╗███████╗███████╗",
                "╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝╚══════╝",
                "                                                                                                ",
            ], new(97, 23));
            _highlight.ForegroundColor = new Color(255, 161, 173);

            _highlight2 = new(
            [
                "███████╗███████╗███████╗███████╗",
                "╚══════╝╚══════╝╚══════╝╚══════╝",
            ], new(61, 14));
            _highlight2.ForegroundColor = new Color(255, 161, 173);
            
            _gameManager.AddDrawable(_title);
            _gameManager.AddDrawable(_highlight);
            _gameManager.AddDrawable(_highlight2);
        }

        protected override void ExecuteOption(int index)
        {
            switch (index)
            {
                case 0:
                    _gameManager.Start();
                    UIManager.Instance.ShowMenu(MenuType.OverworldMenu);
                    break;

                case 1:
                    if (GameManager.Instance.HasSave) _gameManager.LoadParty();
                    else Environment.Exit(0);
                    break;

                case 2:
                    Environment.Exit(0);
                    break;
            }
        }

        public override void Enter()
        {
            base.Enter();
            _gameManager.AddDrawable(_title);
            _gameManager.AddDrawable(_highlight);
            _gameManager.AddDrawable(_highlight2);
        }

        public override void Leave()
        {
            base.Leave();
            _gameManager.RemoveDrawable(_title);
            _gameManager.RemoveDrawable(_highlight);
            _gameManager.RemoveDrawable(_highlight2);
        }
    }
}
