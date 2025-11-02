namespace PiounitAdventure;

public class LevelSystem
{
    public int CurrentLevel { get; private set; } = 1;
    public int CurrentXp { get; private set; } = 0;
    public int XpToNextLevel => 10 + CurrentLevel * 20;

    private Statistics? _linkedStatistics;

    public void AssignStatistics(ref Statistics stats)
    {
        _linkedStatistics = stats;
    }

    public void AddXp(int amount)
    {
        CurrentXp += amount;
        if (CurrentXp >= XpToNextLevel) LevelUp();
    }

    private void LevelUp()
    {
        CurrentLevel++;
        Console.WriteLine("Level up to level " + CurrentLevel + " !!");
        
        _linkedStatistics?.IncrementLevel(StatisticsType.Health, 1);
        _linkedStatistics?.IncrementLevel(StatisticsType.Mana, 1);
        _linkedStatistics?.IncrementLevel(StatisticsType.Attack, 1);
        _linkedStatistics?.IncrementLevel(StatisticsType.Armor, 1);
        
        Console.WriteLine("Choose a stat to up : HP / Attack / Mana / Luck");
        
        string? input = Console.ReadLine();
        if (input != null) ApplyLevelUpChoice((StatisticsType)int.Parse(input), 3);
    }
    
    public void ApplyLevelUpChoice(StatisticsType choice, float byAmount)
    {
        _linkedStatistics?.IncrementLevel(choice, byAmount);
    }
}
