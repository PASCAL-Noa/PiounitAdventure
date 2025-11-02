using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class DarkHole : Spell
    {
        public DarkHole() : base("DarkHole", "Throw a Dark Hole", SpellCategory.Darkness)
        {
            Range = 2;
            PM = 5;
            Damage = 15;
        }
    }
}
