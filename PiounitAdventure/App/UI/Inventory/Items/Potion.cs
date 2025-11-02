namespace PiounitAdventure
{
    public class Potion : Item
    {
        public int HealAmount { get; }

        public Potion(string name, string description, int healAmount) : base(name, description, ItemCategory.Potion)
        {
            HealAmount = healAmount;
        }

        public override void Use()
        {
            Console.WriteLine($"{Name} used ! Healing {HealAmount} PV.");
            GameManager.Instance.Player.Statistic.Increment(StatisticsType.Health, HealAmount);
        }
    }
}
