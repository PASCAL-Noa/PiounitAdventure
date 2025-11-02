using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public enum UIPosition
    {
        TopLeft,
        TopCenter,
        TopRight,
        BottomLeft,
        BottomCenter,
        BottomRight,
        Left,
        Center,
        Right,
    }

    public enum MenuType
    {
        OverworldMenu,
        Main,
        Inventory,
        Battle,
        AttackBattle,
        Statistic,


        MenuNumber,
    }

    public abstract class UIMenu
    {
        protected string _title;
        protected List<string> _optionsStr;
        protected List<Text> _options = new();
        protected int _selectedIndex = 0;
        protected UIPosition _position;
        public MenuType Type;

        protected int _longestString = 0;

        private int _origineX;
        private int _origineY;
        protected int _uiX;
        protected int _uiY;

        protected bool _uiChange = true;
        protected bool _uiShowed = true;
        public bool IsVisible => _uiShowed;

        protected GameManager _gameManager;
        protected GameConsole _gameConsole;

        protected Text _upBorder;
        protected Text _downBorder;
        protected int menuWidth;
        protected int menuHeight;


        public UIMenu(MenuType type, string title, List<string> options, UIPosition uiPosition)
        {
            Type = type;
            _title = title;
            _optionsStr = options;

            foreach (string option in _optionsStr)
            {
                if (option.Length > _longestString)
                {
                    _longestString = option.Length;
                }
            }

            // for the < > and the space
            _longestString += 6;

            menuWidth = _longestString;
            menuHeight = _optionsStr.Count + 2;

            _gameManager = GameManager.Instance;
            _gameConsole = _gameManager.GameConsole;

            for (int i = 0; i < _optionsStr.Count; i++)
            {
                Text t = new(" ", new(0, 0));
                t.BackgroundColor = new(0, 0, 0);
                _options.Add(t);
            }

            _position = uiPosition;
            _origineX = Console.CursorLeft;
            _origineY = Console.CursorTop;
            _uiX = 0;
            _uiY = 0;

            _upBorder = new(("+" + new string('-', menuWidth+2) + "+"), new(0, 0));
            _upBorder.BackgroundColor = new(0, 0, 0);
            _downBorder = new(("+" + new string('-', menuWidth+2) + "+"), new(0, 0));
            _downBorder.BackgroundColor = new(0, 0, 0);
            
            switch (_position)
            {
                case UIPosition.TopLeft:
                    _uiX = 0;
                    _uiY = 0;
                    break;
                case UIPosition.TopCenter:
                    _uiX = (_gameConsole.WindowWidth - menuWidth) / 2;
                    _uiY = 0;
                    break;
                case UIPosition.TopRight:
                    _uiX = _gameConsole.WindowWidth - menuWidth;
                    _uiY = 0;
                    break;
                case UIPosition.Left:
                    _uiX = 0;
                    _uiY = (_gameConsole.WindowHeight - menuHeight) / 2;
                    break;
                case UIPosition.Center:
                    _uiX = (_gameConsole.WindowWidth - menuWidth) / 2;
                    _uiY = (_gameConsole.WindowHeight - menuHeight) / 2;
                    break;
                case UIPosition.Right:
                    _uiX = _gameConsole.WindowWidth - menuWidth;
                    _uiY = (_gameConsole.WindowHeight - menuHeight) / 2;
                    break;
                case UIPosition.BottomLeft:
                    _uiX = 0;
                    _uiY = _gameConsole.WindowHeight - menuHeight - 1;
                    break;
                case UIPosition.BottomCenter:
                    _uiX = (_gameConsole.WindowWidth - menuWidth) / 2;
                    _uiY = _gameConsole.WindowHeight - menuHeight - 1;
                    break;
                case UIPosition.BottomRight:
                    _uiX = _gameConsole.WindowWidth - menuWidth;
                    _uiY = _gameConsole.WindowHeight - menuHeight - 1;
                    break;
            }
            
            _upBorder.Position = new(_uiX, _uiY);
            _downBorder.Position = new(_uiX, _uiY + menuHeight-1);
            
        }

        public virtual void Display(ref GameConsole gameConsole)
        {
            if (!_uiShowed) return;
            if (!_uiChange) return;

            for (int i = 0; i < _options.Count; i++)
            {
                _options[i].Position = new(_uiX, _uiY + i + 1);
                if (i == _selectedIndex)
                {
                    string line = $"| >  {_optionsStr[i].PadRight(menuWidth - 6)}  < |";
                    _options[i].Content = line;
                }
                else
                {
                    string line = $"|    {_optionsStr[i].PadRight(menuWidth - 6)}    |";
                    _options[i].Content = line;
                }
            }

            _uiChange = false;
        }

        public virtual void HandleInput()
        {
            switch (GameManager.Instance.InputManager.CurrentPressedKey)
            {
                case ConsoleKey.UpArrow:
                    _selectedIndex = (_selectedIndex - 1 + _options.Count) % _options.Count;
                    _uiChange = true;
                    break;
                case ConsoleKey.DownArrow:
                    _selectedIndex = (_selectedIndex + 1) % _options.Count;
                    _uiChange = true;
                    break;
                case ConsoleKey.Enter:
                    ExecuteOption(_selectedIndex);
                    _uiChange = true;
                    break;
                case ConsoleKey.M:
                    Leave();
                    break;
            }
        }

        public virtual void Enter()
        {
            
            _uiShowed = true;
            
            _gameManager.AddDrawable(_upBorder);
            _gameManager.AddDrawable(_downBorder);
            
            foreach (var option in _options)
            {
                _gameManager.AddDrawable(option);
            }
        }

        public virtual void Leave()
        {
            _uiShowed = false;
            
            _upBorder.Destroy(true);
            _downBorder.Destroy(true);
            
            foreach (var option in _options)
            {
                option.Destroy(true);
            }
            
            _gameManager.RemoveDrawable(_upBorder);
            _gameManager.RemoveDrawable(_downBorder);
            
            foreach (var option in _options)
            {
                _gameManager.RemoveDrawable(option);
            }
        }

        protected abstract void ExecuteOption(int index);




    }
}
