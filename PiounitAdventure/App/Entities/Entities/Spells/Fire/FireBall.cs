using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class FireBall : Spell
    {
        public FireBall() : base("FireBall", "Throw a fireball", SpellCategory.Fire)
        {
            Range = 5;
            PM = 5;
            Damage = 7;
        }
    }
}
