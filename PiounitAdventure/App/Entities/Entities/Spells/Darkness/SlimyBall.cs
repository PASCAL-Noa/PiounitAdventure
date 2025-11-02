using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class SlimyBall : Spell
    {
        public SlimyBall() : base("SlimyBall", "Stick slimy ball", SpellCategory.Darkness)
        {
            Range = 3;
            PM = 5;
            Damage = 7;
        }
    }
}
