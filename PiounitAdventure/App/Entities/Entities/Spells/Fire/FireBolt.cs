using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class FireBolt : Spell
    {
        public FireBolt() : base("FireBolt", "Throw a firebolt", SpellCategory.Fire)
        {
            Range = 7;
            PM = 5;
            Damage = 5;
        }
    }
}
