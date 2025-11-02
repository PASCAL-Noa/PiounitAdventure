using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class IceSpike : Spell
    {
        public IceSpike() : base("IceSpike", "Throw a Ice Pike", SpellCategory.Ice)
        {
            Range = 10;
            PM = 3;
            Damage = 5;
        }
    }
}
