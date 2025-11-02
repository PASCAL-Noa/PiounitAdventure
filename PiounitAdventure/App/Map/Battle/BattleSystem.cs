namespace PiounitAdventure;

public class BattleSystem
{

    private Queue<LivingEntity> _turnQueue = new();
    private Dictionary<LivingEntity, Sprite> _displayQueue = new();
    private BattlePattern _pattern;

    private Player Player => GameManager.Instance.Player;
    private GameConsole GameConsole => GameManager.Instance.GameConsole;
    
    private bool _isPlayerTurn = false;
    private bool _isMobTurn = false;
    private bool _isFighting = false;

    private Mob _currentMob;
    private float _turnProgress = 0.0f;
    private float _turnDuration = 5.0f;
    
    public List<SpawnPoint> EnemySpawn = new();
    public List<SpawnPoint> PlayerSpawn = new();
    private SpawnPoint _selectedSpawn;
    private int _selectedSpawnIndex;

    public BattleSystem() {}

    private void PlacePlayerOnBattleMap()
    {
        Player.Position = _selectedSpawn.Position;
        _turnQueue.Enqueue(Player);
        _displayQueue[Player] = new Sprite(Player.Icon, new());
        GameManager.Instance.AddDrawable(_displayQueue[Player]);
    }

    public void NextPlacement()
    {
        _selectedSpawnIndex += 1;
        _selectedSpawn = PlayerSpawn[_selectedSpawnIndex%PlayerSpawn.Count];
        Player.Position = _selectedSpawn.Position;
    }

    public void PreviousPlacement()
    {
        _selectedSpawnIndex -= 1;
        if (_selectedSpawnIndex < 0) _selectedSpawnIndex = PlayerSpawn.Count - 1;
        _selectedSpawn = PlayerSpawn[_selectedSpawnIndex%PlayerSpawn.Count];
        Player.Position = _selectedSpawn.Position;
    }

    public void Start(BattlePattern pattern)  
    {
        _pattern = pattern;
        Player.IsInBattle = true;
        Player.HasChoosePlace = false;
        Player.StartBattle();

        float Priority = Player.Statistic.GetStatistic(StatisticsType.MovementPoint);
        bool isPlayerFirst = true;
        foreach (var mob in pattern.Entities)
        {
            _displayQueue[mob] = new Sprite(mob.Icon, new());
            GameManager.Instance.AddDrawable(_displayQueue[mob]);
            mob.TargetedPlayer = Player;
            mob.InBattle = true;
            if (mob.Statistic.GetStatistic(StatisticsType.MovementPoint) > Priority) 
                isPlayerFirst = false;
        }
        
        _turnQueue.Clear();

        var rand = new Random(); ;
        int playerSpawnIndex = rand.Next(PlayerSpawn.Count);
        _selectedSpawn = PlayerSpawn[playerSpawnIndex];
        _selectedSpawnIndex = playerSpawnIndex;
        
        if (isPlayerFirst)
        {
            PlacePlayerOnBattleMap();
        }
        

        foreach (var entity in pattern.Entities)
        {
            int randomPositionIndex = rand.Next(EnemySpawn.Count);
            
            entity.Position = EnemySpawn[randomPositionIndex].Position;
            GameManager.Instance.UnregisterEntity(EnemySpawn[randomPositionIndex]);
            EnemySpawn.Remove(EnemySpawn[randomPositionIndex]);
            
            _turnQueue.Enqueue(entity);
            GameManager.Instance.RegisterEntity(entity);
        }
        
        if (!isPlayerFirst)
        {
            PlacePlayerOnBattleMap();
        }

        _isFighting = true;
    }

    public void Update()
    {

        if (IsBattleOver()) return;
        if (!Player.HasChoosePlace) return;
        if (_isPlayerTurn) return;
        if (_isMobTurn) return;
        
        LivingEntity currentEntity = _turnQueue.Dequeue();

        if (currentEntity.IsDead)
        {
            _displayQueue[currentEntity].Destroy(true);
            GameManager.Instance.RemoveDrawable(_displayQueue[currentEntity]);
            _displayQueue.Remove(currentEntity);
            return;
        }

        if (currentEntity is Player player)
        {
            player.ChangeAction(PlayerAction.Move);
            _isPlayerTurn = true;
        }
        else
        {
            HandleEnemyTurn(currentEntity as Mob);
        }

        _turnQueue.Enqueue(currentEntity);

        LivingEntity[] entities = _turnQueue.ToArray();
        for (int i = 0; i < entities.Length; i++)
        {
            Sprite sprite = _displayQueue[entities[entities.Length - i - 1]];
            sprite.Position = new Vector2(227, 50 - 6 * i);
            if (i == 0)
                sprite.ForegroundColor = new Color(255, 125, 0);
            else 
                sprite.ForegroundColor = new Color(0, 125, 255);
        }
        
    }

    private void End()
    {
        AudioManager.Instance.PlaySound(Music.Music2);
        if (Player.IsDead)
        {
            Debug.Log("Vous avez perdu...");
            GameManager.Instance.UnregisterAllEntities();
            GameManager.Instance.IsRunning = false;
            UIManager.Instance.ShowMenu(MenuType.Main);
            var dir = new DirectoryInfo(Map.DataFolder + "Saves/");
            dir.Delete(true);
            return;
        }
        Debug.Log("Victoire !");
        GameManager.Instance.UnregisterAllEntities();
        GameManager.Instance.LoadParty();
        UIManager.Instance.ShowMenu(MenuType.OverworldMenu);
        Player.HasWinBattle = true;
        Player.IsInBattle = false;
        Player.HasChoosePlace = false;
        ApplyBattleRewards();
    }
    
    private void ApplyBattleRewards()
    {
        int totalXp = _pattern.Entities.OfType<Mob>().Sum(m => m.ExperienceReward);
        Player.LevelSystem.AddXp(totalXp);
        Player.Inventory.AddItem(new Potion("Potion Gobeline", "Heal 5 PV", 5));
        Debug.Log($"Vous gagnez {totalXp} XP !");
        Debug.Log("Retour à l’overworld...");
    }

    private void HandleEnemyTurn(Mob enemy)
    {
        Player.ChangeAction(PlayerAction.Waiting);
        _isMobTurn = true;
        enemy.Statistic.Increment(StatisticsType.MovementPoint, 10);
        enemy.IsTurn = true;
    }
    
    public void FinishMobTurn(Mob reference)
    {
        _isMobTurn = false;
        _turnProgress = 0.0f;
        reference.IsTurn = false;
    }

    public void FinishPlayerTurn()
    {
        Player.Statistic.SetStatistic(StatisticsType.MovementPoint, Player.Statistic.GetMaximum(StatisticsType.MovementPoint));
        Player.Statistic.Increment(StatisticsType.Mana, Player.Statistic.GetMaximum(StatisticsType.Mana)*0.50f);
        _isPlayerTurn = false;
        _turnProgress = 0.0f;
    }

    public void PerformAttack(LivingEntity attacker, LivingEntity? target = null)
    {
        if (target == null) return;

        float damage = attacker.Statistic.GetStatistic(StatisticsType.Attack);
        target.Damage(damage);
        
        Debug.Log($"{attacker.id} inflige {damage} dégâts à {target.id}");
    }

    private bool IsBattleOver()
    {
        if (!_isFighting) return true;
        if (Player == null) return true;
        if (Player.IsDead || _pattern.Entities.All(e => e.IsDead) || _pattern.Entities.Count <= 0)
        {
            _isFighting = false;
            End();
            return true;
        }

        return false;
    }
    
    
}
