namespace PiounitAdventure;

public class Gate : LivingEntity
{

    private MapID _destinationMap;
    private Vector2 _destinationPosition = new();

    public MapID DestinationMap
    {
        get => _destinationMap;
        set => _destinationMap = value;
    }
    public Vector2 DestinationPosition     
    {
        get => _destinationPosition;
        set => _destinationPosition = value;
    }

    public Gate() : base(new())
    {
        Statistic.SetStatistic(StatisticsType.Health, 10);
        Content = new[] { " " };
    }

    public void GoTo()
    {
        ref GameManager manager = ref GameManager.Instance;
        manager.UnregisterAllEntities();
        manager.CurrentMap.LoadLevel(DestinationMap);
        manager.Player.Position = DestinationPosition;
    }

    public override void Action() { }
}