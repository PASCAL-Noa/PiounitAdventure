using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    

    public class UIManager
    {
        private bool _isInventorySet = false;

        public UIMenu CurrentMenu;
        public UIMenu PreviousMenu;

        private UIMenu[] _menus;

        public static UIManager? Instance;

        public UIManager()
        {
            Instance = this;

            _menus = new UIMenu[((int)MenuType.MenuNumber)];


            _menus[(int)MenuType.OverworldMenu] = new GeneralUI();
            _menus[(int)MenuType.Main] = new MainMenu();
            _menus[(int)MenuType.Battle] = new BattleUI();
            _menus[(int)MenuType.Statistic] = new StatisticUI();

        }

        public void ShowMenu(MenuType type)
        {
            if (CurrentMenu != null)
            {
                PreviousMenu = CurrentMenu;
            }

            CurrentMenu = _menus[(int)type];
            CurrentMenu.Enter();
        }

        public void LeaveMenu()
        {
            if (CurrentMenu != null)
            {
                CurrentMenu.Leave();
            }
        }

        public void Update(ref GameConsole console)
        {
            if (GameManager.Instance.Player != null && !_isInventorySet)
            {
                _menus[(int)MenuType.Inventory] = new InventoryMenu(GameManager.Instance.Player.Inventory);
                _menus[(int)MenuType.AttackBattle] = new AttackUI();
                _isInventorySet = true;
            }

            for (int i = 0; i < _menus.Length; i++)
            {
                if (_menus[i] == null) continue;
                if (_menus[i].Type != CurrentMenu.Type && _menus[i].IsVisible)
                {
                    _menus[i].Leave();
                }
            }

            CurrentMenu?.Display(ref console);
            CurrentMenu?.HandleInput();
        }
    }
}