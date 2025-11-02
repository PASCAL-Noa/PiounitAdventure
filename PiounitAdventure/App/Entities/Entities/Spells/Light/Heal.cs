using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class Heal : Spell
    {
        public Heal() : base("Heal", "Heal yourself", SpellCategory.Light)
        {
            Range = 2;
            PM = 5;
            Damage = 10;
        }

        public override void Use(LivingEntity caster, LivingEntity enemy)
        {
            caster.Statistic.Decrement(StatisticsType.Mana, PM);
            caster.Statistic.Increment(StatisticsType.Health, Damage);
        }
    }
}
