using PiounitAdventure;

namespace TestUnit;

public class StatisticsTU
{
    private Statistics stats;

    [SetUp]
    public void Setup()
    {
        stats = new Statistics();
        stats.SetStatistic(StatisticsType.Health, 10);
        stats.SetStatistic(StatisticsType.Attack, 5);
    }
    
    [TestCase(StatisticsType.Health, 10)]
    [TestCase(StatisticsType.Attack, 5)]
    [TestCase(StatisticsType.Mana, 0)] 
    public void Test_GetStatistic(StatisticsType type, int expected)
    {
        Assert.That(stats.GetStatistic(type), Is.EqualTo(expected));
        Assert.That(stats.GetMaximum(type), Is.EqualTo(expected));
    }
    
    [TestCase(StatisticsType.Health, 5, 10)]
    [TestCase(StatisticsType.Attack, 10, 5)] 
    [TestCase(StatisticsType.Mana, 3, 0)]
    public void Test_Increment_ShouldClamp(StatisticsType type, int increment, int expected)
    {
        stats.Increment(type, increment);
        Assert.That(stats.GetStatistic(type), Is.EqualTo(expected));
    }
    
    [TestCase(StatisticsType.Health, 3, 7)]
    [TestCase(StatisticsType.Health, 20, 0)] 
    [TestCase(StatisticsType.Mana, 5, 0)]
    public void Test_Decrement_ShouldClamp(StatisticsType type, int decrement, int expected)
    {
        stats.Decrement(type, decrement);
        Assert.That(stats.GetStatistic(type), Is.EqualTo(expected));
    }
    
    [TestCase(StatisticsType.Health, 5, 15)]
    [TestCase(StatisticsType.Mana, 3, 3)] 
    public void Test_IncrementLevel(StatisticsType type, int increment, int expected)
    {
        stats.IncrementLevel(type, increment);
        Assert.That(stats.GetStatistic(type), Is.EqualTo(expected));
        Assert.That(stats.GetMaximum(type), Is.EqualTo(expected));
    }
    
    [TestCase(StatisticsType.Health, 5, 5)]
    [TestCase(StatisticsType.Health, 20, 0)] 
    [TestCase(StatisticsType.Mana, 5, 0)]     
    public void Test_DecrementLevel_ShouldClamp(StatisticsType type, int decrement, int expected)
    {
        stats.DecrementLevel(type, decrement);
        Assert.That(stats.GetStatistic(type), Is.EqualTo(expected));
        Assert.That(stats.GetMaximum(type), Is.EqualTo(expected));
    }
    
    [TestCase(StatisticsType.Health, 2, 6f)]
    [TestCase(StatisticsType.Mana, 1, 3f)]
    public void Test_GetStatisticScaled(StatisticsType type, int level, float expected)
    {
        var s = new Statistics(); 
        float scaled = s.GetStatisticScaled(type, level);
        Assert.That(scaled, Is.EqualTo(expected));
    }
    
    
    [TestCase(StatisticsType.Health, -1)]
    [TestCase(StatisticsType.Mana, -5)]
    public void Test_Increment_Negative_ShouldThrow(StatisticsType type, int value)
    {
        Assert.Throws<ArgumentException>(() => stats.Increment(type, value));
    }

    [TestCase(StatisticsType.Health, -1)]
    [TestCase(StatisticsType.Attack, -10)]
    public void Test_Decrement_Negative_ShouldThrow(StatisticsType type, int value)
    {
        Assert.Throws<ArgumentException>(() => stats.Decrement(type, value));
    }

    [TestCase(StatisticsType.Health, -1)]
    [TestCase(StatisticsType.Mana, -5)]
    public void Test_IncrementLevel_Negative_ShouldThrow(StatisticsType type, int value)
    {
        Assert.Throws<ArgumentException>(() => stats.IncrementLevel(type, value));
    }

    [TestCase(StatisticsType.Health, -1)]
    [TestCase(StatisticsType.Attack, -5)]
    public void Test_DecrementLevel_Negative_ShouldThrow(StatisticsType type, int value)
    {
        Assert.Throws<ArgumentException>(() => stats.DecrementLevel(type, value));
    }
}
