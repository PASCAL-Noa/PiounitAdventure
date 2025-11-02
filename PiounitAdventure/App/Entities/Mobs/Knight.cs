namespace PiounitAdventure;

public class Knight : Mob
{

    public Knight()
    {
        Statistic.SetStatistic(StatisticsType.Health, 15);
        Statistic.SetStatistic(StatisticsType.Mana, 5);
        Statistic.SetStatistic(StatisticsType.Attack, 2);
        Statistic.SetStatistic(StatisticsType.Armor, 8);
        Statistic.SetStatistic(StatisticsType.MovementPoint, 7);
        Statistic.SetStatistic(StatisticsType.Range, 1);
        Statistic.SetStatistic(StatisticsType.Luck, 1);
        Statistic.SetStatistic(StatisticsType.AttackRange, 2);

        ExperienceReward = 5;
        
        BattleMap = MapID.FightGobelin;
        LinkedWave = [typeof(Knight), typeof(Gobelin)];
        WaveMaximum = 3;
        
        Content = ["K"];
        BackgroundColor = new Color(0, 255, 255);
    }
}