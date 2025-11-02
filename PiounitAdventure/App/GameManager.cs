using System.Diagnostics;
using Newtonsoft.Json;

namespace PiounitAdventure
{
    public class GameManager
    {
        public bool IsRunning
        {
            get; 
            set;
        } = true;
        public static GameManager Instance;

        public GameConsole GameConsole;
        public BattleSystem BattleSystem = new();
        public InputManager InputManager = new();
        public UIManager? _uiManager;
        public AudioManager AudioManager;

        private Player _player;
        private Map _currentMap = new ();
        private Gate _nextMap = null;

        public Player Player => _player;
        public Map CurrentMap => _currentMap;
        public Gate NextMap {
            get => _nextMap;
            set => _nextMap = value;
        }
        
        private HashSet<DrawableObject> _displayedElements = new();
        private event Action DrawCall;
        private event Action DrawCallUI;
        private event Action EntitiesScript;
        
        private readonly JsonSerializerSettings _settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
        private Stopwatch _timer = new Stopwatch();

        public bool HasSave => File.Exists(Map.SaveFolder);
        public float DeltaTimeSecond => _timer.ElapsedMilliseconds /  1000.0f;
        public float DeltaTimeMillis => _timer.ElapsedMilliseconds;

        public GameManager()
        {
            Instance = this;

            GameConsole = new GameConsole ();
            _uiManager = new UIManager ();

            AudioManager = new AudioManager();
        }

        #region Session Loading
        public void Start()
        {
            
            IsRunning = true;

            _player = new(new(20, 20));
            UIManager.Instance.LeaveMenu();

            _currentMap.LoadLevel(MapID.Lobby);
            
            Debug.Log("Starting a new game...");
            UIManager.Instance.ShowMenu(MenuType.OverworldMenu);

            //AudioManager.Instance.PlaySound(Music.Music3);


        }

        public void SaveParty()
        {
            Debug.Log("Saving...");
            
            _player.DisconnectedMap = _currentMap.CurrentLoadedMap;
            string playerSave = JsonConvert.SerializeObject(_player, _settings);
            string mapSave = JsonConvert.SerializeObject(_currentMap, _settings);
            var dir = new DirectoryInfo(Map.DataFolder + "Saves/");
            if (!dir.Exists)
                dir.Create();
            File.WriteAllLines(Map.SaveFolder, [playerSave]);
            File.WriteAllLines(Map.GetSaveForMap(_currentMap.CurrentLoadedMap), [mapSave]);
            
        }

        public void LoadPlayer()
        {
            UnregisterEntity(Player);
            string[] save = File.ReadAllLines(Map.SaveFolder);
            
            Player? player = JsonConvert.DeserializeObject<Player>(save[0], _settings);
            _player = player ?? new();
        }

        public void LoadParty()
        {
            Debug.Log("Loading...");
            IsRunning = true;
            UIManager.Instance?.LeaveMenu();

            string[] save = File.ReadAllLines(Map.SaveFolder);
            
            Player? player = JsonConvert.DeserializeObject<Player>(save[0], _settings);
            _player = player ?? new();
            string[] map = File.ReadAllLines(Map.GetSaveForMap(player.DisconnectedMap));
            Map? savedMap = JsonConvert.DeserializeObject<Map>(map[0], _settings);
            if (savedMap is not null)
                savedMap.LoadLevel(player.DisconnectedMap);
            else
            {
                Debug.Error("Invalid map format saved load new one");
                savedMap = new();
                savedMap.LoadLevel(MapID.Lobby);
            }
            
            _currentMap = savedMap;
            UIManager.Instance.ShowMenu(MenuType.OverworldMenu);

        }
        #endregion

        #region Entity Management

        public void RegisterEntity(Entity entity)
        {
            EntitiesScript += entity.Action;
            AddDrawable(entity);
        }

        public void UnregisterEntity(Entity entity)
        {
            EntitiesScript -= entity.Action;
            RemoveDrawable(entity);
        }

        public DrawableObject? GetObjectAt(int x, int y)
        {
            Vector2 position = new(x, y);
            foreach (var displayedElement in _displayedElements)
            {
                if (displayedElement is not Entity) continue;
                if (displayedElement.Position == position) return displayedElement;
            }
            return null;
        }

        public void UnregisterAllEntities()
        {
            foreach (var displayedElement in _displayedElements)
            {
                if (displayedElement is Entity entity)
                {
                    UnregisterEntity(entity);
                }
                else
                {
                    RemoveDrawable(displayedElement);
                }
            }
        }

        #endregion

        #region Draw Management

        public void AddDrawable(DrawableObject drawable)
        {
            if (_displayedElements.Contains(drawable)) return;
            
            _displayedElements.Add(drawable);
            DrawCall += drawable.Draw;
            DrawCallUI += drawable.DrawUI;
        }

        public void RemoveDrawable(DrawableObject drawable)
        {
            if (drawable == null) return;
            if (!_displayedElements.Contains(drawable)) return;

            drawable.Destroy(true);
            DrawCall -= drawable.Draw;
            DrawCallUI -= drawable.DrawUI;
            _displayedElements.Remove(drawable);
        }

        #endregion

        public void Run()
        {
            
            while (IsRunning)
            {
                _timer.Start();
                
                // Tools and debugs
                InputManager.HandleInput();
                Debug.Update();

                // Draw map
                GameConsole.Display();

                //Music
                if (AudioManager.Instance.NeedToReset)
                    AudioManager.PlaySound(Music.Music2);

                // UI and game core
                UIManager.Instance?.Update(ref GameConsole);
                BattleSystem.Update();

                // entity draw and update
                EntitiesScript?.Invoke();
                
                DrawCallUI?.Invoke();
                DrawCall?.Invoke();

                // Collision with player / entities
                if (_player is null) continue;
                bool hasInteraction = false;
                foreach (var entity in _currentMap.LoadedEntity)
                {
                    if (entity.Position == _player.Position)
                    {
                        if (!_player.IsInteracting && !entity.IsDead)
                            _player.OnInteractionEnter(entity);
                        hasInteraction = true;
                    }
                }
                if (_player.IsInteracting && !hasInteraction)
                    _player.OnInteractionExit();

                if (NextMap != null)
                {
                    Debug.Log("Interacting with Gate");
                    SaveParty();
                    UnregisterAllEntities();
                    LoadPlayer();
                    CurrentMap.LoadLevel(NextMap.DestinationMap);
                    Player.Position = NextMap.DestinationPosition;
                    UIManager.Instance.ShowMenu(MenuType.OverworldMenu);
                    NextMap = null;
                }
                
                _timer.Restart();
                
            }
        }
        
        public void StartBattle(Mob mob)
        {
            AudioManager.Instance.PlaySound(Music.Music3);
            SaveParty();
            UnregisterAllEntities();
            _currentMap.LoadLevel(MapID.FightGobelin, false);
            LoadPlayer();
            var pattern = new BattlePattern(mob.GetWave());
            Debug.Log($"Un combat commence contre {mob.id} !");
            UIManager.Instance?.ShowMenu(MenuType.Battle);
            BattleSystem.Start(pattern);
        }
    }
}