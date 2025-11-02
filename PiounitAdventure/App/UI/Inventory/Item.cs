using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public enum ItemCategory
    {
        All,
        Potion,
        KeyItem
    }

    public abstract class Item
    {
        public string Name { get; }
        public string Description { get; }
        public ItemCategory Category { get; }

        public Item(string name, string description, ItemCategory category)
        {
            Name = name;
            Description = description;
            Category = category;
        }

        public abstract void Use();
    }
}
