using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class ShadowKnife : Spell
    {
        public ShadowKnife() : base("ShadowKnife", "Throw shadow knife", SpellCategory.Darkness)
        {
            Range = 2;
            PM = 5;
            Damage = 13;
        }
    }
}
