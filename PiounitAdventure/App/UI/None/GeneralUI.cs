using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class GeneralUI : UIMenu
    {
        private List<Mob> _mobs;
        private PNJ _pnj;
        private bool _displayMobList = false;
        private bool _displayPNJText = false;
        private List<Text> _mobTexts = new();
        private bool _textIsDraw;

        public GeneralUI() : base(MenuType.OverworldMenu, "GeneralUI", new List<string>() { "Interact", "Stats" }, UIPosition.BottomLeft)
        {
            menuWidth = _gameConsole.WindowWidth;
            
            menuHeight = 7;
            _uiY -= 2;

            for (int i = 0; i < 4; i++)
            {
                Text t = new(" ", new(0, 0));
                t.BackgroundColor = new(0, 0, 0);
                _mobTexts.Add(t);
                _gameManager.AddDrawable(t);
                _textIsDraw = true;
            }

            _upBorder   = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY));
            _downBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY + menuHeight - 1));
            
            _upBorder.BackgroundColor = new Color(0, 0, 0);
            _downBorder.BackgroundColor = new Color(0, 0, 0);

            _gameManager.AddDrawable(_upBorder);
            _gameManager.AddDrawable(_downBorder);


        }

        public override void Display(ref GameConsole gameConsole)
        {
            int innerWidth = menuWidth - 2;

            string optionLine = "| ";
            for (int i = 0; i < _optionsStr.Count; i++)
            {
                if (i == _selectedIndex)
                {
                    if (!_displayMobList && !_displayPNJText)
                    {
                        optionLine += $"> {_optionsStr[i]} < ";
                    }
                    else if (!_displayPNJText)
                    {
                        optionLine += $"> Fight < ";
                    }
                    else
                    {
                        optionLine += $"> {_pnj.PNJText} < ";
                    }
                }
                else
                {
                    if (!_displayMobList && !_displayPNJText)
                        optionLine += $"{_optionsStr[i]}   ";
                    else
                        optionLine += " ";
                }
            }

            _options[0].Position = new(_uiX, _uiY + 1);
            _options[0].Content = optionLine.PadRight(menuWidth - 1) + "|";
            _options[0].BackgroundColor = new Color(0, 0, 0);
            _options[0].ForegroundColor = new Color(255, 255, 255);
            Console.ResetColor();

            if (_displayMobList)
            {
                if (_gameManager.Player.EntityInteracting is not Mob entity)
                {
                    _displayMobList = false;
                    return;
                }

                int startY = _uiY + 2;

                for (int i = 0; i < _mobs.Count; i++)
                {
                    _mobTexts[i].Position = new(_uiX, startY + i);
                    _mobTexts[i].BackgroundColor = new Color(0, 0, 0);
                    Console.ResetColor();

                    string filterLine = " ";
                    filterLine += $" Name: {_mobs[i].GetType().Name}";
                    filterLine += $" Health: {_mobs[i].Statistic.GetStatistic(StatisticsType.Health)}";
                    filterLine += $" Mana: {_mobs[i].Statistic.GetStatistic(StatisticsType.Mana)}";
                    filterLine += $" Attack: {_mobs[i].Statistic.GetStatistic(StatisticsType.Attack)}";
                    filterLine += $" Armor: {_mobs[i].Statistic.GetStatistic(StatisticsType.Armor)}";
                    filterLine += $" Range: {_mobs[i].Statistic.GetStatistic(StatisticsType.Range)}";
                    filterLine += $" Luck: {_mobs[i].Statistic.GetStatistic(StatisticsType.Luck)}";
                    filterLine += $" MovementPoint: {_mobs[i].Statistic.GetStatistic(StatisticsType.MovementPoint)}";
                    filterLine += $" AttackRange: {_mobs[i].Statistic.GetStatistic(StatisticsType.AttackRange)}";

                    filterLine = filterLine.PadRight(innerWidth, ' ');

                    _mobTexts[i].Content = $"|{filterLine}|";
                }

                //_options[0].Position = new(_uiX, _uiY + 2);
                //_options[0].Content = filterLine.PadRight(menuWidth - 1) + "|";
                //_options[0].BackgroundColor = new Color(0, 0, 0);
                //_options[0].ForegroundColor = new Color(255, 255, 255);
                //Console.ResetColor();

            }
            else
            {
                int startY = _uiY + 2;

                for (int i = 0; i < 4; i++)
                {
                    _mobTexts[i].Position = new(_uiX, startY + i);
                    _mobTexts[i].BackgroundColor = new Color(0, 0, 0);
                    Console.ResetColor();

                    string filterLine = " ";
                    filterLine = filterLine.PadRight(innerWidth, ' ');

                    _mobTexts[i].Content = $"|{filterLine}|";
                }
            }

            _upBorder.Position = new(_uiX, _uiY);
        }

        public override void HandleInput()
        {
            switch (GameManager.Instance.InputManager.CurrentPressedKey)
            {
                case ConsoleKey.LeftArrow:
                    _selectedIndex = (_selectedIndex - 1 + _options.Count) % _options.Count;
                    break;
                case ConsoleKey.RightArrow:
                    _selectedIndex = (_selectedIndex + 1) % _options.Count;
                    break;
                case ConsoleKey.Enter:
                    _uiChange = true;
                    ExecuteOption(_selectedIndex);
                    break;
            }
        }


        protected override void ExecuteOption(int index)
        {
            switch (index)
            {
                case 0:
                {
                    //AudioManager.Instance.PlaySound(Music.Music1, true);

                    if (!_displayMobList || !_displayPNJText)
                    {

                        if (_gameManager.Player.EntityInteracting is Mob entity)
                        {
                            _mobs = entity.GetWave();
                            _displayMobList = true;
                        }
                        else if (_gameManager.Player.EntityInteracting is PNJ pnj)
                        {
                            _pnj = pnj;
                            _displayPNJText = true;
                        }
                        //GameManager.Instance.StartBattle(entity);
                    }
                    else if (!_displayPNJText)
                    {
                        GameManager.Instance.StartBattle(_gameManager.Player.EntityInteracting as Mob);
                    }
                    else
                    {
                        _displayPNJText = false;
                    }

                    break;
                }
                case 1:
                {
                    UIManager.Instance?.LeaveMenu();
                    UIManager.Instance?.ShowMenu(MenuType.Statistic);
                    break;
                }
            }
        }

        public override void Enter()
        {
            base.Enter();
            foreach (var mob in _mobTexts)
            {
                _gameManager.AddDrawable(mob);
            }
        }

        public override void Leave()
        {
            base.Leave();
            _displayMobList = false;
            _displayPNJText = false;
            if (_mobTexts != null)
            {
                foreach (var mobText in _mobTexts)
                {
                    mobText.Destroy(true);
                }
            }
        }
    }
}
