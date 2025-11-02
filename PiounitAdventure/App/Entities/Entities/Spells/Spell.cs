using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public enum SpellCategory
    {
        Fire,
        Ice,
        Darkness,
        Light,
    }

    public abstract class Spell
    {

        public string Name { get; private set; }
        public string Description { get; private set; }

        public SpellCategory Category { get; private set; }

        private bool _isUnlocked = true;

        public bool IsUnlocked
        {
            get => _isUnlocked;

            set
            {
                if (_isUnlocked != value)
                {
                    _isUnlocked = value;
                }
            }
        }


        private int _range;

        public int Range
        {
            get => _range;

            set
            {
                if (_range != value)
                {
                    _range = value;
                }
            }
        }


        private int _pm;

        public int PM
        {
            get => _pm;

            set
            {
                if (_pm != value)
                {
                    _pm = value;
                }
            }
        }


        private int _damage;

        public int Damage
        {
            get => _damage;

            set
            {
                if (_damage != value)
                {
                    _damage = value;
                }
            }
        }

        public virtual void Use(LivingEntity caster, LivingEntity enemy)
        {
            caster.Statistic.Decrement(StatisticsType.Mana, PM);
            enemy.Damage(Damage);
        }

        public Spell(string name, string description, SpellCategory category)
        {
            Name = name;
            Description = description;
            Category = category;
        }

    }
}
