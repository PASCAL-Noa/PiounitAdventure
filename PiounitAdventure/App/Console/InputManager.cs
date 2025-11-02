using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class InputManager
    {

        private ConsoleKey _currentPressedKey;
        public ConsoleKey CurrentPressedKey
        {
            get => _currentPressedKey;
            private set => _currentPressedKey = value;
        }

        public void HandleInput()
        {
            if (Console.KeyAvailable)
                CurrentPressedKey = Console.ReadKey(true).Key;
            else CurrentPressedKey = 0;
        }
        
    }
}
