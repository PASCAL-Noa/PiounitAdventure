namespace PiounitAdventure;

public class LivingEntity : Entity
{
    
    private LevelSystem _levelSystem = new();
    private Statistics _statistics = new();
    public LevelSystem LevelSystem => _levelSystem;
    public Statistics Statistic => _statistics;
    public bool IsDead =>  Statistic.GetStatistic(StatisticsType.Health) <= 0;
    
    private String _name;
    public String Name { get => _name; protected set => _name = value; }
    
    public string[] Icon { get; set; } = new []{""};
    
    public event Action? OnDie;
    public event Action<float>? OnTakeDamage;

    public LivingEntity(Vector2 position) : base(position)
    {
        LevelSystem.AssignStatistics(ref _statistics);
        
        OnDie += () => {
            GameManager.Instance.UnregisterEntity(this);
        };
    }

    public void Damage(float damage)
    {
        if (damage <= 0) return;

        Statistic.Decrement(StatisticsType.Health, damage);
        OnTakeDamage?.Invoke(damage);

        if (Statistic.GetStatistic(StatisticsType.Health) <= 0)
            OnDie?.Invoke();
    }

    public override void Draw()
    {
        if (IsDead) return;
        base.Draw();
    }
}
