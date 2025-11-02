using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    
    public class BattleUI : UIMenu
    {

        private BattleSystem _battleSystem;
        
        public BattleUI() : base(MenuType.Battle, "Battle Menu", new List<string>() { "Attack", "Spell", "Move", "Inventory", "Pass turn" }, UIPosition.BottomLeft)
        {
            menuWidth = _gameConsole.WindowWidth;
            menuHeight = _optionsStr.Count + 2;
            _uiY += 1;

            _upBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY));
            _downBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY + menuHeight - 1));

            _upBorder.BackgroundColor = new Color(0, 0, 0);

            _gameManager.AddDrawable(_upBorder);
            _gameManager.AddDrawable(_downBorder);
            
            _battleSystem = _gameManager.BattleSystem;
        }

        public override void Display(ref GameConsole gameConsole)
        {
            int innerWidth = menuWidth - 2;

            for (int i = 0; i < _options.Count; i++)
            {
                _options[i].Position = new(_uiX, _uiY + i + 1);

                string content;
                if (i == _selectedIndex)
                {
                    content = $"> {_optionsStr[i]} <";
                }
                else
                {
                    content = $"   {_optionsStr[i]}";
                }

                content = content.PadRight(innerWidth, ' ');

                _options[i].Content = $"|{content}|";
            }
        }

        public override void Enter()
        {
            _upBorder.BackgroundColor = new Color(0,0,0);
            _downBorder.BackgroundColor = new Color(0,0,0);
            base.Enter();
        }


        protected override void ExecuteOption(int index)
        {
            if (_gameManager.Player.CurrentAction == PlayerAction.Waiting) return;
            switch (index)
            {
                case 0:
                    _gameManager.Player.ChangeAction(PlayerAction.Attack);
                    break;
                case 1:
                    UIManager.Instance.LeaveMenu();
                    UIManager.Instance.ShowMenu(MenuType.AttackBattle);
                    break;
                case 2:
                    _gameManager.Player.ChangeAction(PlayerAction.Move);
                    break;
                case 3:
                    UIManager.Instance.LeaveMenu();
                    UIManager.Instance.ShowMenu(MenuType.Inventory);
                    break;
                case 4:
                    _battleSystem.FinishPlayerTurn();
                    _gameManager.Player.ChangeAction(PlayerAction.Waiting);
                    break;
            }
        }
    }
}
