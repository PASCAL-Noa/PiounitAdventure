using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class IcePillar : Spell
    {
        public IcePillar() : base("IcePillar", "Throw a Ice Pillar", SpellCategory.Ice)
        {
            Range = 5;
            PM = 10;
            Damage = 20;
        }
    }
}
