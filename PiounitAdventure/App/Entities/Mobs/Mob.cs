using System.Reflection;

namespace PiounitAdventure;

public class Mob : LivingEntity
{
    
    private int _experienceReward = 0; 
    private MapID _battleMap = MapID.FightGobelin;
    private List<Mob> _generatedEnemies = new List<Mob>();
    private int _waveMaximum = 0;
    private Player? _targetedPlayer;

    private bool _isInBattle = false;
    private bool _isMobTurn = false;
    
    private float timeoutProgress = 0.0f;
    private float timeoutDuration = 10.0f;
    
    private float progress = 0.0f;
    private float actionDuration = 0.2f;

    public bool InBattle
    {
        get => _isInBattle;
        set => _isInBattle = value;
    }
    
    public bool IsTurn
    {
        get => _isMobTurn;
        set => _isMobTurn = value;
    }

    public int ExperienceReward {
        get => _experienceReward;
        set => _experienceReward = value;
    }
    public MapID BattleMap {
        get => _battleMap;
        set => _battleMap = value;
    }
    public List<Mob> GeneratedEnemies => _generatedEnemies;

    public Type[] LinkedWave
    {
        get; 
        set;
    }
    public Player? TargetedPlayer
    {
        get => _targetedPlayer; 
        set => _targetedPlayer = value;
    }

    public int WaveMaximum
    {
        get => _waveMaximum;
        set => _waveMaximum = value;
    }

    public Mob() : base(new Vector2())
    {
        Icon =
            [
                "╔══════════╗",
                "║  /\\_/\\   ║",
                "║ ( o o )  ║",
                "║ ==_Y_==  ║",
                "║   `-'    ║",
                "╚══════════╝",
            ];
    }

    public List<Mob> GetWave()
    {
        if (GeneratedEnemies.Count > 0) 
            return GeneratedEnemies;
        
        var rand = new Random();
        int wave = rand.Next(WaveMaximum) + 1;
        for (int i = 0; i < wave; i++)
        {
            ConstructorInfo? infos = LinkedWave[rand.Next(LinkedWave.Length)].GetConstructor([]);
            if (infos != null)
                GeneratedEnemies.Add(infos.Invoke([]) as Mob);
        }

        return GeneratedEnemies;
    }

    public override void Action()
    {
        base.Action();

        if (!InBattle) return;
        if (!IsTurn) return;

        timeoutProgress += GameManager.Instance.DeltaTimeSecond;
        if (timeoutProgress >= timeoutDuration)
        {
            GameManager.Instance.BattleSystem.FinishMobTurn(this);
            timeoutProgress = 0.01f;
            return;
        }

        if (progress < actionDuration)
        {
            progress += 0.01f;
            return;
        }

        progress = 0.0f;
        
        Vector2 direction = TargetedPlayer.Position - Position;
        if (direction.Magnitude < Statistic.GetStatistic(StatisticsType.AttackRange))
        {
            GameManager.Instance.BattleSystem.PerformAttack(this, TargetedPlayer);
            GameManager.Instance.BattleSystem.FinishMobTurn(this);
            return;
        } 
        
        direction.Normalize();
        if (Statistic.GetStatistic(StatisticsType.MovementPoint) > 0)
        {
            Statistic.Decrement(StatisticsType.MovementPoint, 1);
            Move((int)Math.Floor(direction.X + 0.5f), (int)Math.Floor(direction.Y + 0.5f));
            Destroy(true);
            return;
        }
        GameManager.Instance.BattleSystem.FinishMobTurn(this);
    }
}
