using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class FlameThrower : Spell
    {
        public FlameThrower() : base("FlameThrower", "Throw fire", SpellCategory.Fire)
        {
            Range = 3;
            PM = 5;
            Damage = 10;
        }
    }
}
