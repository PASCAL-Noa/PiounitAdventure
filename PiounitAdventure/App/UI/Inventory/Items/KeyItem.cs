using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class KeyItem : Item
    {
        public KeyItem(string name, string description): base(name, description, ItemCategory.KeyItem) { }

        public override void Use()
        {
            Console.WriteLine($"{Name} used ! (Key Object)");
        }
    }
}
