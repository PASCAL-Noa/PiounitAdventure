namespace PiounitAdventure;

public class MegaKnight : Mob
{

    public MegaKnight()
    {
        Statistic.SetStatistic(StatisticsType.Health, 20);
        Statistic.SetStatistic(StatisticsType.Mana, 12);
        Statistic.SetStatistic(StatisticsType.Attack, 8);
        Statistic.SetStatistic(StatisticsType.Armor, 10);
        Statistic.SetStatistic(StatisticsType.MovementPoint, 6);
        Statistic.SetStatistic(StatisticsType.Range, 3);
        Statistic.SetStatistic(StatisticsType.Luck, 3);
        Statistic.SetStatistic(StatisticsType.AttackRange, 2);

        ExperienceReward = 10;
        
        BattleMap = MapID.FightGobelin;
        LinkedWave = [typeof(MegaKnight), typeof(Knight), typeof(Gobelin)];
        WaveMaximum = 4;
        
        Content = ["M"];
        BackgroundColor = new Color(1, 29, 131);
    }
}