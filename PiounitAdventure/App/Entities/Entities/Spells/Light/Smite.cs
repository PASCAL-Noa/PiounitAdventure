using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class Smite : Spell
    {
        public Smite() : base("Smite", "Smite the shit out of the enemy", SpellCategory.Light)
        {
            Range = 2;
            PM = 5;
            Damage = 10;
        }
    }
}
