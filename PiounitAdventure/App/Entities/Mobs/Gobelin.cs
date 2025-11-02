namespace PiounitAdventure;

public class Gobelin : Mob
{
    public Gobelin()
    {
        Statistic.SetStatistic(StatisticsType.Health, 10);
        Statistic.SetStatistic(StatisticsType.Mana, 5);
        Statistic.SetStatistic(StatisticsType.Attack, 3);
        Statistic.SetStatistic(StatisticsType.Armor, 5);
        Statistic.SetStatistic(StatisticsType.MovementPoint, 6);
        Statistic.SetStatistic(StatisticsType.Range, 1);
        Statistic.SetStatistic(StatisticsType.Luck, 0);
        Statistic.SetStatistic(StatisticsType.AttackRange, 2);
        ExperienceReward = 3;

        BattleMap = MapID.FightGobelin;
        LinkedWave = [typeof(Gobelin), typeof(Witch)];
        WaveMaximum = 2;

        Content = ["G"];
        BackgroundColor = new Color(0, 125, 0);
    }
    
}