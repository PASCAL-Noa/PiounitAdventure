namespace PiounitAdventure;

public class Witch : Mob
{
    public Witch()
    {
        Statistic.SetStatistic(StatisticsType.Health, 10);
        Statistic.SetStatistic(StatisticsType.Mana, 12);
        Statistic.SetStatistic(StatisticsType.Attack, 5);
        Statistic.SetStatistic(StatisticsType.Armor, 1);
        Statistic.SetStatistic(StatisticsType.MovementPoint, 2);
        Statistic.SetStatistic(StatisticsType.Range, 8);
        Statistic.SetStatistic(StatisticsType.Luck, 2);
        Statistic.SetStatistic(StatisticsType.AttackRange, 2);

        ExperienceReward = 8;
                
        BattleMap = MapID.FightGobelin;
        LinkedWave = [typeof(Witch), typeof(Knight), typeof(Gobelin)];
        WaveMaximum = 4;

        Content = ["W"];
        BackgroundColor = new Color(160, 0, 255);
    }
    
}