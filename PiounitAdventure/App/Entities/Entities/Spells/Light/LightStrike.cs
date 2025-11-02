using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class LightStrike : Spell
    {
        public LightStrike() : base("LightStrike", "Strike with light attack", SpellCategory.Light)
        {
            Range = 2;
            PM = 5;
            Damage = 10;
        }
    }
}
