using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace PiounitAdventure
{
    public class StatisticUI : UIMenu
    {

        Player Player => _gameManager.Player;

        List<Text> _statsText = new();
        private Text _goBack = new(" ", new(0, 0));

        bool _textIsDraw = false;

        int statsPerLine = 3;
        int lineCount;
        int columnWidth;

        string[] statsOrder;

        public StatisticUI() : base(MenuType.Statistic, "Statistic Menu", new List<string>(), UIPosition.BottomLeft)
        {
            menuWidth = _gameConsole.WindowWidth;

            menuHeight = 6;
            _uiY -= 3;

            for (int i = 0; i < 4; i++)
            {
                Text t = new(" ", new(0, 0));
                t.BackgroundColor = new(0, 0, 0);
                _statsText.Add(t);
                _gameManager.AddDrawable(t);
                _textIsDraw = true;
            }

            _upBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY));
            _downBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY + menuHeight - 1));

            _upBorder.BackgroundColor = new Color(0, 0, 0);
            _downBorder.BackgroundColor = new Color(0, 0, 0);

            _gameManager.AddDrawable(_upBorder);
            _gameManager.AddDrawable(_downBorder);
        }

        public override void Display(ref GameConsole gameConsole)
        {
            for (int i = 0; i < lineCount; i++)
            {
                _statsText[i].Position = new(_uiX, _uiY + i + 1);
                _statsText[i].BackgroundColor = new Color(0, 0, 0);
                Console.ResetColor();

                int startIndex = i * statsPerLine;
                int endIndex = Math.Min(startIndex + statsPerLine, statsOrder.Length);

                string lineContent = " ";
                for (int j = startIndex; j < endIndex; j++)
                {
                    lineContent += statsOrder[j].PadRight(columnWidth);
                }

                int missing = statsPerLine - (endIndex - startIndex);
                for (int k = 0; k < missing; k++)
                {
                    lineContent += "".PadRight(columnWidth);
                }

                lineContent = lineContent.PadRight(menuWidth - 2, ' ');

                _statsText[i].Content = $"|{lineContent}|";
            }

            _goBack.Position = new(_uiX, _uiY + menuHeight - 2);
            _goBack.BackgroundColor = new Color(0, 0, 0);
            _goBack.Content = "| Press I to go back.".PadRight(menuWidth - 1) + "|";

            _upBorder.Position = new(_uiX, _uiY);
        }

        protected override void ExecuteOption(int index)
        {
            switch (index)
            {
                case 0:
                    UIManager.Instance.LeaveMenu();
                    if (UIManager.Instance.PreviousMenu.Type != MenuType.Main)
                        UIManager.Instance.ShowMenu(UIManager.Instance.PreviousMenu.Type);
                    return;
            }
        }

        public override void HandleInput()
        {
            switch (GameManager.Instance.InputManager.CurrentPressedKey)
            {
                case ConsoleKey.I:
                    _uiChange = true;
                    ExecuteOption(0);
                    break;
            }
        }

        public override void Enter()
        {
            

            statsOrder = new string[]
            {
                $"Health: {Player.Statistic.GetStatistic(StatisticsType.Health)}",
                $"Armor: {Player.Statistic.GetStatistic(StatisticsType.Armor)}",
                $"MovementPoint: {Player.Statistic.GetStatistic(StatisticsType.MovementPoint)}",
                $"Mana: {Player.Statistic.GetStatistic(StatisticsType.Mana)}",
                $"Attack: {Player.Statistic.GetStatistic(StatisticsType.Attack)}",
                $"Range: {Player.Statistic.GetStatistic(StatisticsType.Range)}",
                $"Luck: {Player.Statistic.GetStatistic(StatisticsType.Luck)}",
                $"AttackRange: {Player.Statistic.GetStatistic(StatisticsType.AttackRange)}"
            };

            lineCount = (int)Math.Ceiling(statsOrder.Length / (double)statsPerLine);

            columnWidth = statsOrder.Max(s => s.Length) + menuWidth / 4;

            foreach (var item in _statsText)
            {
                _gameManager.AddDrawable(item);
            }

            _gameManager.AddDrawable(_goBack);
            base.Enter();

        }

        public override void Leave()
        {
            base.Leave();

            _goBack.Destroy(true);

            foreach (var t in _statsText)
            {
                t.Destroy(true);
            }

            _textIsDraw = false;

            _gameManager.RemoveDrawable(_goBack);

            foreach (var t in _statsText)
            {
                _gameManager.RemoveDrawable(t);
            }

        }
    }
}
