using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class AttackUI : UIMenu
    {

        private bool _choosingFilter = true;
        private bool _hasChoosesFilter = false;
        private SpellCategory _currentFilter = SpellCategory.Fire;
        private List<Spell> _spells;
        private List<Spell> _filteredSpells;
        private int _selectedFilterIndex = 0;

        private List<Text> _spellTexts = new();
        private List<string> _spellStr = new();
        private Text _goBack = new(" ", new(0, 0));

        private Player _player => _gameManager.Player;
        private bool _textIsDraw;

        private BattleSystem _battleSystem;
        private List<LivingEntity> _enemies;
        private bool _isChoosingEnemies = false;

        public AttackUI() : base(MenuType.Battle, "Attack Menu", new List<string>() { "Fire", "Ice", "Darkness", "Light" }, UIPosition.BottomLeft)
        {

            _spells = new List<Spell>()
            {
                new FireBall(),
                new FireBolt(),
                new FlameThrower(),
                new Smite(),
                new LightStrike(),
                new Heal(),
                new DarkHole(),
                new SlimyBall(),
                new ShadowKnife(),
                new IcePillar(),
                new IceShield(),
                new IceSpike()
            };

            UpdateFilteredItems();

            _filteredSpells = GetItemsByCategory(SpellCategory.Fire);

            for (int i = 0; i < _filteredSpells.Count; i++)
            {
                _spellStr.Add((_filteredSpells[i].Name) + " - " + (_filteredSpells[i].Description));
            }

            foreach (string item in _spellStr)
            {
                if (item.Length > _longestString)
                {
                    _longestString = item.Length;
                }
            }

            for (int i = 0; i < _spellStr.Count; i++)
            {
                Text t = new(" ", new(0, 0));
                t.BackgroundColor = new(0, 0, 0);
                _spellTexts.Add(t);
                _gameManager.AddDrawable(t);
                _textIsDraw = true;
            }

            // for the < > and the space
            _longestString += 6;

            menuHeight = _optionsStr.Count + _spellStr.Count + 2;


            menuWidth = _gameConsole.WindowWidth;
            menuHeight = _optionsStr.Count + 2;

            _uiY -= 1;

            _upBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY + 1));
            _downBorder = new Text(new(new string('+', 1) + new string('-', menuWidth - 2) + new string('+', 1)), new(0, _uiY + menuHeight));

            _upBorder.BackgroundColor = new Color(0, 0, 0);
            _goBack.BackgroundColor = _upBorder.BackgroundColor;

            _gameManager.AddDrawable(_upBorder);
            _gameManager.AddDrawable(_downBorder);

            _battleSystem = _gameManager.BattleSystem;
        }

        public List<Spell> GetItemsByCategory(SpellCategory category)
        {
            return _spells.Where(i => i.Category == category).ToList();
        }

        private void UpdateFilteredItems()
        {
            _filteredSpells = GetItemsByCategory(_currentFilter);
            _selectedIndex = 0;
            _uiChange = true;
        }

        public override void Display(ref GameConsole gameConsole)
        {
            if (!_uiShowed) return;
            if (!_uiChange) return;

            string filterLine = "| ";
            for (int i = 0; i < _optionsStr.Count; i++)
            {
                if (i == _selectedFilterIndex && _choosingFilter)
                {
                    filterLine += $"> {_optionsStr[i]} < ";
                }
                else
                {
                    filterLine += $"{_optionsStr[i]}   ";
                }
            }

            _options[0].Position = new(_uiX, _uiY + 2);
            _options[0].Content = filterLine.PadRight(menuWidth - 1) + "|";
            _options[0].BackgroundColor = new Color(0, 0, 0);
            _options[0].ForegroundColor = new Color(255, 255, 255);
            Console.ResetColor();

            int startY = _uiY + 2;

            if (_filteredSpells.Count != 0 && _spellTexts.Count != 0)
            {
                for (int j = 0; j < _filteredSpells.Count; j++)
                {
                    _spellTexts[j].Position = new(_uiX, startY + j + 1);
                    _spellTexts[j].BackgroundColor = new Color(0, 0, 0);
                    Console.ResetColor();

                    if (j == _selectedIndex && !_choosingFilter)
                    {
                        string itemLine = $"| > {_filteredSpells[j].Name} - {_filteredSpells[j].Description} <";
                        _spellTexts[j].Content = itemLine.PadRight(menuWidth - 1) + "|";
                        _spellTexts[j].ForegroundColor = new Color(200, 200, 0);
                        Console.ResetColor();
                    }
                    else
                    {
                        string itemLine = $"|   {_filteredSpells[j].Name} - {_filteredSpells[j].Description}";
                        _spellTexts[j].Content = itemLine.PadRight(menuWidth - 1) + "|";
                        _spellTexts[j].ForegroundColor = new Color(255, 255, 255);
                        Console.ResetColor();
                    }
                }
            }

            _goBack.Position = new(_uiX, startY + _filteredSpells.Count + 1);
            _goBack.Content = "| Press I to go back.".PadRight(menuWidth - 1) + "|";


            _downBorder.Position = new(_uiX, startY + _filteredSpells.Count + 2);

            Console.ResetColor();
        }

        protected override void ExecuteOption(int index)
        {
            if (_choosingFilter)
            {
                switch (index)
                {
                    case 0:
                        _currentFilter = SpellCategory.Fire;
                        UpdateFilteredItems();
                        break;
                    case 1:
                        _currentFilter = SpellCategory.Ice;
                        UpdateFilteredItems();
                        break;
                    case 2:
                        _currentFilter = SpellCategory.Darkness;
                        UpdateFilteredItems();
                        break;
                    case 3:
                        _currentFilter = SpellCategory.Light;
                        UpdateFilteredItems();
                        break;
                    case 4:
                        UIManager.Instance?.LeaveMenu();
                        if (UIManager.Instance?.PreviousMenu.Type != MenuType.Main)
                            UIManager.Instance?.ShowMenu(UIManager.Instance.PreviousMenu.Type);
                        break;
                }
            }
            else
            {
                if (_filteredSpells.Count > 0 && _hasChoosesFilter)
                {
                    _player.ChosenSpell = _filteredSpells[index];
                    _player.ChangeAction(PlayerAction.Spell);
                    if (UIManager.Instance?.PreviousMenu.Type != MenuType.Main)
                        UIManager.Instance?.ShowMenu(UIManager.Instance.PreviousMenu.Type);
                    UIManager.Instance?.ShowMenu(MenuType.Battle);

                }
            }
        }

        public override void HandleInput()
        {
            if (_choosingFilter)
            {
                switch (GameManager.Instance.InputManager.CurrentPressedKey)
                {
                    case ConsoleKey.LeftArrow:
                        _selectedFilterIndex = (_selectedFilterIndex - 1 + _options.Count) % _options.Count;
                        _uiChange = true;
                        ExecuteOption(_selectedFilterIndex);
                        break;
                    case ConsoleKey.RightArrow:
                        _selectedFilterIndex = (_selectedFilterIndex + 1) % _options.Count;
                        _uiChange = true;
                        ExecuteOption(_selectedFilterIndex);
                        break;
                    case ConsoleKey.Enter:
                        _uiChange = true;
                        _hasChoosesFilter = true;
                        ExecuteOption(_selectedFilterIndex);
                        _choosingFilter = false;
                        break;
                    case ConsoleKey.I:
                        _uiChange = true;
                        ExecuteOption(4);
                        break;
                }
            }
            else
            {
                switch (GameManager.Instance.InputManager.CurrentPressedKey)
                {
                    case ConsoleKey.UpArrow:
                        if (_filteredSpells.Count > 0)
                            _selectedIndex = (_selectedIndex - 1 + _filteredSpells.Count) % _filteredSpells.Count;
                        _uiChange = true;
                        break;
                    case ConsoleKey.DownArrow:
                        if (_filteredSpells.Count > 0)
                            _selectedIndex = (_selectedIndex + 1) % _filteredSpells.Count;
                        _uiChange = true;
                        break;
                    case ConsoleKey.Enter:
                        if (_filteredSpells.Count > 0)
                            ExecuteOption(_selectedIndex);
                        _uiChange = true;
                        break;
                    case ConsoleKey.I:
                        _choosingFilter = true;
                        _hasChoosesFilter = false;
                        _uiChange = true;
                        _selectedIndex = 0;
                        break;
                }
            }
        }

        public override void Enter()
        {

            _upBorder.BackgroundColor = new Color(0, 0, 0);
            _downBorder.BackgroundColor = new Color(0, 0, 0);

            foreach (var spell in _spellTexts)
            {
                _gameManager.AddDrawable(spell);
            }

            _gameManager.AddDrawable(_goBack);
            base.Enter();
        }

        public override void Leave()
        {
            base.Leave();
            _goBack.Destroy(true);

            foreach (var t in _spellTexts)
            {
                t.Destroy(true);
            }

            _textIsDraw = false;

            _gameManager.RemoveDrawable(_goBack);

            foreach (var t in _spellTexts)
            {
                _gameManager.RemoveDrawable(t);
            }
        }

    }
}
