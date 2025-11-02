namespace PiounitAdventure;

public enum PlayerAction
{
   SelectPlacement,
   Waiting,
   Move,
   Attack,
   Spell,
}  

public class Player : LivingEntity
{
   
   private Inventory _inventory = new();
   public Inventory Inventory => _inventory;
   private InventoryMenu _inventoryMenu;
   public bool HasWinBattle;
   public bool IsInBattle;
   public bool HasChoosePlace = false;
   public MapID DisconnectedMap { get; set; } = MapID.Lobby;

   private bool _isActionChanged = true;
   private bool _canUseHere = true;
   private PlayerAction _playerAction = PlayerAction.SelectPlacement;
   public Spell? ChosenSpell;

   private Sprite _movementSelector ;
   private Sprite _attackSelector   ;
   private Sprite _spellSelector    ;
   private Text   _selector         ;
   
   private Sprite   _lifeDisplay  ;
   private Sprite   _manaDisplay  ;

   private GameManager _manager = GameManager.Instance;
    public Entity? EntityInteracting => InteractingEntity;
    public PlayerAction CurrentAction => _playerAction;

   
   public Player() : base(new(0, 0)) { }
   
   public Player(Vector2 position) : base(position)
   {
      
      Statistic.SetStatistic(StatisticsType.Health, 20);
      Statistic.SetStatistic(StatisticsType.Mana, 10);
      Statistic.SetStatistic(StatisticsType.Attack, 2);
      Statistic.SetStatistic(StatisticsType.Armor, 2);
      Statistic.SetStatistic(StatisticsType.Range, 3);
      Statistic.SetStatistic(StatisticsType.Luck, 1);
      Statistic.SetStatistic(StatisticsType.MovementPoint, 6);
      Statistic.SetStatistic(StatisticsType.AttackRange, 2);
      
      _inventory.AddItem(new Potion("Potion", "Heal 5 PV", 5));
      _inventory.AddItem(new Potion("Super Potion", "Heal 10 PV", 10));
      _inventory.AddItem(new KeyItem("Miner's Key", "Open the door of Moria"));

      _inventoryMenu = new InventoryMenu(_inventory);

   }

   #region Actions

   public void StartBattle()
   {
      
      Icon =
      [
         "╔══════════╗",
         "║     __   ║",
         "║ ___( o)> ║",
         "║ \\ <_. )  ║",
         "║  `---'   ║",
         "╚══════════╝",
      ];
      
      _movementSelector = new("", new Vector2(0, 1));
      _attackSelector   = new("", new Vector2(0, 1));
      _spellSelector    = new("", new Vector2(0, 1));
      _selector         = new("@", new Vector2(0, 1));
      
      _lifeDisplay = new(["Health", "██████████████████▓╗", "╚══════════════════╝"], new Vector2(90, 53));
      _lifeDisplay.ForegroundColor = new(255, 0, 0);
      _manaDisplay = new(["Mana", "██████████████████▓╗", "╚══════════════════╝"], new Vector2(130, 53));
      _manaDisplay.ForegroundColor = new(0, 0, 255);
      
      _movementSelector.ForegroundColor = new(180, 255, 180);
      _attackSelector.ForegroundColor   = new(255, 180, 180);
      _spellSelector.ForegroundColor    = new(180, 180, 255);
      
      _manager.AddDrawable(_lifeDisplay);
      _manager.AddDrawable(_manaDisplay);
      
      _manager.AddDrawable(_movementSelector);
      _manager.AddDrawable(_attackSelector);
      _manager.AddDrawable(_spellSelector);
      _manager.AddDrawable(_selector);
   }

   public void ChangeAction(PlayerAction action)
   {
      if (!HasChoosePlace) return;
      _playerAction = action;
      _isActionChanged = true;
   }

   public override void Action()
   {
      base.Action();
      if (IsInBattle) BattleAction();
      else OverworldAction();
   }

   private void OverworldAction()
   {
      switch (GameManager.Instance.InputManager.CurrentPressedKey)
      {
         case ConsoleKey.P:
            _manager.SaveParty();
            break;
         case ConsoleKey.Q:
            Left();
            break;
         case ConsoleKey.D:
            Right();
            break;
         case ConsoleKey.Z:
            Up();
            break;
         case ConsoleKey.S:
            Down();
            break;
         case ConsoleKey.Spacebar:
            if (InteractingEntity is Gate gate)
            {
               break;
            }
            if (InteractingEntity is Mob entity)
            {
               GameManager.Instance.StartBattle(entity);
            }
            if (InteractingEntity is PNJ pnj)
            {
               //GameManager.Instance.StartBattle(entity);
            }

            break;
      }
   }
   
   private void BattleAction()
   {
      if (_playerAction == PlayerAction.SelectPlacement)
      {
         switch (_manager.InputManager.CurrentPressedKey)
         {
            case ConsoleKey.Q:
               _manager.BattleSystem.NextPlacement();
               break;
            case ConsoleKey.D:
               _manager.BattleSystem.PreviousPlacement();
               break;
            case ConsoleKey.Spacebar:
               HasChoosePlace = true;
               ChangeAction(PlayerAction.Move);
               break;
         }

         return;
      }

      if (_isActionChanged)
      {

         switch (_playerAction)
         {
            case PlayerAction.Move:
               ClearSelection();
               
               _movementSelector.Content =
                  ShapeGenerator.GenerateDiamond((int)Statistic.GetStatistic(StatisticsType.MovementPoint));
               _selector.Position = Position + new Vector2(0, 1);
               break;
            case PlayerAction.Attack:
               ClearSelection();

               _attackSelector.Content =
                  ShapeGenerator.GenerateDiamond((int)Statistic.GetStatistic(StatisticsType.AttackRange));
               _selector.Position = Position + new Vector2(0, 1);
               break;
            case PlayerAction.Spell:
               if (ChosenSpell == null)
               {
                  ChangeAction(PlayerAction.Attack);
                  break;
               }
               ClearSelection();

               if (Statistic.GetStatistic(StatisticsType.Mana) < ChosenSpell.PM)
               {
                  ChangeAction(PlayerAction.Attack);
                  break;
               }
               
               _spellSelector.Content =
                  ShapeGenerator.GenerateDiamond(ChosenSpell.Range);
               _selector.Position = Position + new Vector2(0, 1);
               break;
         }

         _isActionChanged = false;
      } 
      
      UpdateDisplay();
      HandleSelector();
      switch (_playerAction)
      {
         case PlayerAction.Move:
            HandleMove();
            break;
         case PlayerAction.Attack:
            HandleAttack();
            break;
         case PlayerAction.Spell:
            HandleSpell();
            break;
         case PlayerAction.Waiting:
            ClearSelection();
            break;
      }
   }

   private void HandleSelector()
   {
      switch (GameManager.Instance.InputManager.CurrentPressedKey)
      {
         case ConsoleKey.Q:
            _selector.Left();
            break;
         case ConsoleKey.D:
            _selector.Right();
            break;
         case ConsoleKey.Z:
            _selector.Up();
            break;
         case ConsoleKey.S:
            _selector.Down();
            break;
         case ConsoleKey.T:
            ChangeAction(PlayerAction.Attack);
            break;
         case ConsoleKey.Y:
            ChangeAction(PlayerAction.Move);
            break;
      }
   }
   
   private void HandleMove()
   {
      _movementSelector.Position = Position - new Vector2((int)Statistic.GetStatistic(StatisticsType.MovementPoint)*2-1, (int)Statistic.GetStatistic(StatisticsType.MovementPoint)-1); ;
      IsInRange(_movementSelector);
      
      switch (_manager.InputManager.CurrentPressedKey) 
      {
         case ConsoleKey.Spacebar:
            if (_canUseHere)
            {
               Vector2 targetPosition = _selector.Position;
               float range = (_selector.Position - Position).Magnitude;
               Statistic.Decrement(StatisticsType.MovementPoint, (int)range);
               Position = targetPosition;
               ChangeAction(PlayerAction.Move);
               _canUseHere = false;
               
            }
            break;
      }
   }
   
   private void HandleAttack()
   {
      _attackSelector.Position = Position - new Vector2((int)Statistic.GetStatistic(StatisticsType.AttackRange)*2-1, (int)Statistic.GetStatistic(StatisticsType.AttackRange)-1);
      IsInRange(_attackSelector);

      switch (_manager.InputManager.CurrentPressedKey) 
      {
         case ConsoleKey.Spacebar:
            if (_canUseHere)
            {
               Vector2 targetPosition = _selector.Position;
               Debug.Log("Can attack");
               ChangeAction(PlayerAction.Attack);
               DrawableObject? entity = GameManager.Instance.GetObjectAt((int)targetPosition.X, (int)targetPosition.Y);
               if (entity is Mob mob)
               {
                  Debug.Log("Is mob " + mob.IsDead);
                  _manager.BattleSystem.PerformAttack(this, mob);
               }
               _manager.BattleSystem.FinishPlayerTurn();
               ChangeAction(PlayerAction.Waiting);
            }
            break;
      }
   }
   
   private void HandleSpell()
   {
      if (ChosenSpell == null) return;
      _spellSelector.Position = Position - new Vector2(ChosenSpell.Range*2-1, (int)ChosenSpell.Range-1);
      IsInRange(_spellSelector);

      switch (_manager.InputManager.CurrentPressedKey) 
      {
         case ConsoleKey.Spacebar:
            if (_canUseHere)
            {
               Vector2 targetPosition = _selector.Position;
               Debug.Log("Can attack");
               ChangeAction(PlayerAction.Spell);
               DrawableObject? entity = GameManager.Instance.GetObjectAt((int)targetPosition.X, (int)targetPosition.Y);
               if (entity is Mob mob)
               {
                  ChosenSpell.Use(this, mob);
               }
            }
            break;
      }
   }

   private void UpdateDisplay()
   {
      GenerateBar(StatisticsType.Mana, _manaDisplay);
      GenerateBar(StatisticsType.Health, _lifeDisplay);
   }

   private void GenerateBar(StatisticsType type, Sprite sprite)
   {
      String bar = "";
      int barMax = 19;
      float current = Statistic.GetStatistic(type) / Statistic.GetMaximum(type);
      int currentMax = (int)(barMax * current);
      for (int i = 0; i < barMax; i++)
      {
         if (i <= currentMax)
         {
            bar += "█";
         }
         else
         {
            bar += "░";
         }
      }

      sprite.Content[1] = bar;
   }

   private void ClearSelection()
   {
      _movementSelector.Destroy(true);
      _spellSelector.Destroy(true);
      _attackSelector.Destroy(true);

      _attackSelector.Content = [""];
      _spellSelector.Content = [""];
      _movementSelector.Content = [""];
   }

   private void IsInRange(Sprite _zone)
   {
      Vector2 relativePosition = _selector.Position - _zone.Position;
      if (relativePosition.Y < 0 || relativePosition.Y >= _zone.Content.Length) return;
      if (relativePosition.X < 0 || relativePosition.X >= _zone.Content[0].Length) return;
      
      if (_zone.Content[(int)relativePosition.Y][(int)relativePosition.X] == '*')
      {
         _selector.ForegroundColor = new Color(150, 200, 150);
         _canUseHere = true;
      }
      else
      {
         _selector.ForegroundColor = new Color(255, 80, 80);
         _canUseHere = false;
      }
   }
   
   #endregion

   #region Interactions

   public override void OnInteractionEnter(Entity other)
   {
      base.OnInteractionEnter(other);
      if (HasWinBattle && other is Mob mob)
      {
         HasWinBattle = false;
         mob.Damage(9999999);
         GameManager.Instance.UnregisterEntity(other);
      }
      if (other is Mob currentMob)
      {
         Debug.Log("Interacting with Mob");
      }
      if (other is Gate gate)
      {
         Debug.Log("Interacting with Gate");
         _manager.NextMap = gate;
      }
      
   }
   
   public override void OnInteractionExit()
   {
      bool isGate = InteractingEntity is Gate;
      base.OnInteractionExit();
      if (isGate) return;
      Debug.Log("Exit interaction");
      UIManager.Instance.LeaveMenu();
      UIManager.Instance.ShowMenu(MenuType.OverworldMenu);
   }
   #endregion
}


