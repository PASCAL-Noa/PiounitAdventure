namespace PiounitAdventure;

public class BigEthan : Mob
{
    public BigEthan()
    {
        Statistic.SetStatistic(StatisticsType.Health, 30);
        Statistic.SetStatistic(StatisticsType.Mana, 30);
        Statistic.SetStatistic(StatisticsType.Attack, 3);
        Statistic.SetStatistic(StatisticsType.Armor, 5);
        Statistic.SetStatistic(StatisticsType.MovementPoint, 12);
        Statistic.SetStatistic(StatisticsType.Range, 8);
        Statistic.SetStatistic(StatisticsType.Luck, 10);
        Statistic.SetStatistic(StatisticsType.AttackRange, 2);

        ExperienceReward = 100;
        
        BattleMap = MapID.FightGobelin;
        LinkedWave = [typeof(BigEthan), typeof(Gobelin), typeof(Knight)];
        WaveMaximum = 4;
        
        Content = ["B"];
        BackgroundColor = new Color(255, 100, 255);
    }
}