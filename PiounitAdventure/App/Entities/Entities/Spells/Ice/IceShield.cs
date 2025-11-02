using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class IceShield : Spell
    {
        public IceShield() : base("IceShield", "Put a Ice Shield around the caster", SpellCategory.Ice)
        {
            Range = 1;
            PM = 10;
            Damage = 20;
        }

        public override void Use(LivingEntity caster, LivingEntity enemy)
        {
            caster.Statistic.Decrement(StatisticsType.Mana, PM);
            caster.Statistic.Increment(StatisticsType.Armor, Damage);
        }
    }
}
