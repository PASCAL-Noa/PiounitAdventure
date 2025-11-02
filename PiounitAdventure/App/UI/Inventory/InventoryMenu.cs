namespace PiounitAdventure
{
    public class InventoryMenu : UIMenu
    {
        private Inventory _inventory;
        private bool _choosingFilter = true;
        private bool _hasChoosesFilter = false;
        private ItemCategory _currentFilter = ItemCategory.All;
        private List<Item> _filteredItems = new();
        private int _selectedFilterIndex = 0;

        private List<Text> _itemTexts = new();
        private List<string> _itemStr = new();
        private Text _goBack = new(" ", new(0, 0));

        private bool _textIsDraw = false;

        public InventoryMenu(Inventory inventory) : base(MenuType.Inventory, "Inventory", new List<string> { "All", "Potion", "Key Item" }, UIPosition.BottomRight)
        {
            _inventory = inventory;
            UpdateFilteredItems();

            _filteredItems = inventory.GetItemsByCategory(ItemCategory.All);

            for (int i = 0; i < _filteredItems.Count; i++)
            {
                _itemStr.Add((_filteredItems[i].Name) + " - " + (_filteredItems[i].Description));
            }

            foreach (string item in _itemStr)
            {
                if (item.Length > _longestString)
                {
                    _longestString = item.Length;
                }
            }

            for (int i = 0; i < _itemStr.Count; i++)
            {
                Text t = new(" ", new(0, 0));
                t.BackgroundColor = new(0, 0, 0);
                _itemTexts.Add(t);
                _gameManager.AddDrawable(t);
                _textIsDraw = true;
            }

            // for the < > and the space
            _longestString += 6;

            menuHeight = _optionsStr.Count + _itemStr.Count + 2;
            menuWidth = _longestString;

            switch (_position)
            {
                case UIPosition.BottomRight:
                    _uiX = _gameConsole.WindowWidth - menuWidth - 4;
                    _uiY = _gameConsole.WindowHeight - menuHeight;
                    break;
            }

            _upBorder = new(("+" + new string('-', menuWidth) + "+"), new(0, 0));
            _downBorder = new(("+" + new string('-', menuWidth) + "+"), new(0, 0));

            _upBorder.BackgroundColor = new Color(137, 81, 41);
            _upBorder.ForegroundColor = new Color(255, 255, 255);
            _downBorder.BackgroundColor = _upBorder.BackgroundColor;
            _downBorder.ForegroundColor = new Color(255, 255, 255);


            _goBack.BackgroundColor = _upBorder.BackgroundColor;

            Console.ResetColor();

            _upBorder.Position = new(_uiX, _uiY);
            _downBorder.Position = new(_uiX, _uiY + menuHeight);
        }

        private void UpdateFilteredItems()
        {
            _filteredItems = _inventory.GetItemsByCategory(_currentFilter);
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

            _options[0].Position = new(_uiX, _uiY + 1);
            _options[0].Content = filterLine.PadRight(menuWidth + 1) + "|";
            _options[0].BackgroundColor = new Color(137, 81, 41);
            _options[0].ForegroundColor = new Color(255, 255, 255);
            Console.ResetColor();

            int startY = _uiY + 1;

            if (_filteredItems.Count != 0 && _itemTexts.Count != 0)
            {
                for (int j = 0; j < _filteredItems.Count; j++)
                {
                    _itemTexts[j].Position = new(_uiX, startY + j + 1);
                    _itemTexts[j].BackgroundColor = new Color(137, 81, 41);
                    Console.ResetColor();

                    if (j == _selectedIndex && !_choosingFilter)
                    {
                        string itemLine = $"| > {_filteredItems[j].Name} - {_filteredItems[j].Description} <";
                        _itemTexts[j].Content = itemLine.PadRight(menuWidth + 1) + "|";
                        _itemTexts[j].ForegroundColor = new Color(200, 200, 0);
                        Console.ResetColor();
                    }
                    else
                    {
                        string itemLine = $"|   {_filteredItems[j].Name} - {_filteredItems[j].Description}";
                        _itemTexts[j].Content = itemLine.PadRight(menuWidth + 1) + "|";
                        _itemTexts[j].ForegroundColor = new Color(255, 255, 255);
                        Console.ResetColor();
                    }
                }
            }

            _goBack.Position = new(_uiX, startY + _filteredItems.Count + 1);
            _goBack.Content = "| Press I to go back.".PadRight(menuWidth + 1) + "|";
            

            _downBorder.Position = new(_uiX, startY + _filteredItems.Count + 2);

            Console.ResetColor();

            _uiChange = false;
        }


        protected override void ExecuteOption(int index)
        {
            if (_choosingFilter)
            {
                switch (index)
                {
                    case 0:
                        _currentFilter = ItemCategory.All;
                        UpdateFilteredItems();
                        break;
                    case 1:
                        _currentFilter = ItemCategory.Potion;
                        UpdateFilteredItems();
                        break;
                    case 2:
                        _currentFilter = ItemCategory.KeyItem;
                        UpdateFilteredItems();
                        break;
                    case 3:
                        UIManager.Instance.LeaveMenu();
                        if (UIManager.Instance.PreviousMenu.Type != MenuType.Main)
                            UIManager.Instance.ShowMenu(UIManager.Instance.PreviousMenu.Type);
                        return;
                }
            }
            else
            {
                if (_filteredItems.Count > 0 && _hasChoosesFilter)
                {
                    Item chosenItem = _filteredItems[index];
                    chosenItem.Use();
                    _inventory.Items.Remove(chosenItem);
                    if (UIManager.Instance.PreviousMenu.Type != MenuType.Main)
                        UIManager.Instance.ShowMenu(UIManager.Instance.PreviousMenu.Type);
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
                        ExecuteOption(3);
                        break;
                }
            }
            else
            {
                switch (GameManager.Instance.InputManager.CurrentPressedKey)
                {
                    case ConsoleKey.UpArrow:
                        if (_filteredItems.Count > 0)
                            _selectedIndex = (_selectedIndex - 1 + _filteredItems.Count) % _filteredItems.Count;
                        _uiChange = true;
                        break;
                    case ConsoleKey.DownArrow:
                        if (_filteredItems.Count > 0)
                            _selectedIndex = (_selectedIndex + 1) % _filteredItems.Count;
                        _uiChange = true;
                        break;
                    case ConsoleKey.Enter:
                        if (_filteredItems.Count > 0)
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

            foreach (var item in _itemTexts)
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

            foreach (var t in _itemTexts)
            {
                t.Destroy(true);
            }

            _textIsDraw = false;

            _gameManager.RemoveDrawable(_goBack);
            
            foreach (var t in _itemTexts)
            {
                _gameManager.RemoveDrawable(t);
            }
        }
    }
}
