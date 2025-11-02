namespace PiounitAdventure;

public enum MapID
{
    Lobby,
    Dungeon1,
    Dungeon2,
    Dungeon3,
    Forest,
    FightGobelin,
    FightKnight,
    FightMegaKnight,
    FightBigEthan,
    FightWitch,
}

public class Map
{
    
    private enum TileType
    {
        Empty,
    
        Gate01,
        Gate10,
        Gate12,
        Gate02,
        Gate20,
        Gate21,
        Gate23,
        Gate32,
        Gate42,
    
        Grass,
        Dirt,
        Stone,
        Water,
        Bridge,
        Cave,
        
        Gobelin,
        Knight,
        MegaKnight,
        BigEthan,
        Witch,
        PNJ,
        
        EnemySpawn,
        PlayerSpawn,
    }
#if DEBUG
    public static readonly string DataFolder = "../../../../";
#else
    public static readonly string DataFolder = "";
#endif
    public static readonly string MapFolder =  "Maps/";
    public static readonly string SaveFolder = DataFolder + "Saves/Save.json";
    
    public static string GetSaveForMap(MapID id)
    {
        return DataFolder + "Saves/" + id.ToString() + ".json";
    }
    
    public static Dictionary<MapID, string> Maps = new()
    {
        { MapID.Lobby,            DataFolder + MapFolder + "Lobby.txt"},
        { MapID.Dungeon1,         DataFolder + MapFolder + "Dungeon_1.txt"},
        { MapID.Dungeon2,         DataFolder + MapFolder + "Dungeon_2.txt"},
        { MapID.Dungeon3,         DataFolder + MapFolder + "Dungeon_3.txt"},
        { MapID.FightGobelin,     DataFolder + MapFolder + "FightGobelin.txt"},
        { MapID.FightKnight,      DataFolder + MapFolder + "FightKnight.txt"},
        { MapID.FightMegaKnight,  DataFolder + MapFolder + "FightMegaKnight.txt"},
        { MapID.FightWitch,       DataFolder + MapFolder + "FightWitch.txt"},
        { MapID.FightBigEthan,    DataFolder + MapFolder + "FightBigEthan.txt"},
    };
    
    private Dictionary<char, TileType> TilesReader = new()
    {
        { '1', TileType.Gate01 },
        { '&', TileType.Gate10 },
        { '²', TileType.Gate12 },
        { '2', TileType.Gate02 },
        { 'é', TileType.Gate20 },
        { '~', TileType.Gate21 },
        { '3', TileType.Gate23 },
        { '"', TileType.Gate32 },
        
        { '.', TileType.Empty },
        { 'g', TileType.Grass },
        { 'd', TileType.Dirt },
        { 's', TileType.Stone },
        { 'w', TileType.Water },
        { 'b', TileType.Bridge },
        { 'c', TileType.Cave },

        { 'G', TileType.Gobelin },
        { 'K', TileType.Knight },
        { 'M', TileType.MegaKnight },
        { 'B', TileType.BigEthan },
        { 'W', TileType.Witch },
        { 'V', TileType.PNJ },
        
        { 'E', TileType.EnemySpawn },
        { 'P', TileType.PlayerSpawn },
    };

    #region Map Generation
    
    private Pixel CreatePixel(int x, int y, char data, Color? f = null, Color? b = null)
    {
        Pixel pixel = new(x, y);
        pixel.Data = data;
        if (f.HasValue) pixel.ForegroundColor = f.Value;
        if (b.HasValue) pixel.BackgroundColor = b.Value;
        return pixel;
    }
    
    private T? CreateMob<T>(GameManager manager, int x, int y) where T : Mob, new()
    {
        if (_hasToLoadEntity)
        {
            T mob = new T();
            mob.Position = new Vector2(x, y);
            _loadedEntity.Add(mob);
            return mob;
        }

        return null;
    }
    
    private Pixel CreateGate(Map instance, int x, int y, MapID destinationMap, Vector2 destinationPosition)
    {
        Gate gate = new Gate();
        gate.Position = new(x, y);
        gate.DestinationMap = destinationMap;
        gate.DestinationPosition = destinationPosition;
        instance._loadedEntity.Add(gate);
        return CreatePixel(x, y, ' ', new(255, 255, 255), new(255, 255, 100));
    } 
    
    #endregion
    
    #region Tile Behaviour
    
    private Dictionary<TileType, Func<Map, GameManager, int, int, Pixel>> TilesAction = new()
    {
        { TileType.Empty, (instance, manager, x, y) =>
            {
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(40, 255, 40));
            } 
        },
        { TileType.Grass, (instance, manager, x, y) =>
            {
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(94, 165, 41));
            } 
        },
        { TileType.Dirt, (instance,manager, x, y) =>
            {
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(115, 62, 10));
            } 
        },
        { TileType.Stone, (instance,manager, x, y) =>
            {
                Pixel pixel = instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(64, 64, 64));
                pixel.IsWalkable = false;
                return pixel;
            } 
        },
        { TileType.Water, (instance,manager, x, y) =>
            {
                Pixel pixel = instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(21, 93, 252));
                pixel.IsWalkable = false;
                return pixel;
            } 
        },
        { TileType.Bridge, (instance,manager, x, y) =>
            {
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(166, 95, 27));
            } 
        },
        { TileType.Cave, (instance,manager, x, y) =>
            {
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(159, 159, 169));
            } 
        },
        { TileType.Gobelin, (instance,manager, x, y) =>
            {
                instance.CreateMob<Gobelin>(manager, x, y);
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(0, 170, 0));
            } 
        },
        { TileType.Knight, (instance,manager, x, y) =>
            {
                instance.CreateMob<Knight>(manager, x, y);
                return instance.CreatePixel(x, y, ' ', new(0, 0, 0), new(56, 213, 190));
            } 
        },
        { TileType.MegaKnight, (instance,manager, x, y) =>
            {
                instance.CreateMob<MegaKnight>(manager, x, y);
                return instance.CreatePixel(x, y, ' ', new(0, 0, 0), new(1, 29, 131));
            } 
        },
        { TileType.BigEthan, (instance,manager, x, y) =>
            {
                instance.CreateMob<BigEthan>(manager, x, y);
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(255, 100, 255));
            } 
        },
        { TileType.Witch, (instance,manager, x, y) =>
            {
                instance.CreateMob<Witch>(manager, x, y);
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(160, 0, 255));
            } 
        },
        { TileType.PNJ, (instance,manager, x, y) =>
            {
                PNJ mob = new PNJ();
                mob.Position = new Vector2(x, y);
                instance._loadedEntity.Add(mob);
                return instance.CreatePixel(x, y, ' ', new(255, 255, 255), new(200, 50, 0));
            }
        },
        { TileType.EnemySpawn, (instance,manager, x, y) =>
            {
                manager.BattleSystem.EnemySpawn.Add(new SpawnPoint(new(x, y), new(255, 0, 0)));
                return instance.CreatePixel(x, y, ' ', null, new(200, 100, 100));
            } 
        },
        { TileType.PlayerSpawn, (instance,manager, x, y) =>
            {
                manager.BattleSystem.PlayerSpawn.Add(new SpawnPoint(new(x, y), new(0, 0, 255)));
                return instance.CreatePixel(x, y, ' ', null, new(100, 200, 100));
            } 
        },
        { TileType.Gate01, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon1, new Vector2(196, 2)) },
        { TileType.Gate10, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Lobby, new Vector2(196, 53)) },
        { TileType.Gate12, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon2, new Vector2(5, 56)) },
        { TileType.Gate02, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon2, new Vector2(6, 9)) },
        { TileType.Gate20, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Lobby, new Vector2(222, 51)) },
        { TileType.Gate21, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon1, new Vector2(238, 58)) },
        { TileType.Gate23, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon3, new Vector2(20, 20)) },
        { TileType.Gate32, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Dungeon2, new Vector2(20, 20)) },
        { TileType.Gate42, (map, manager, x, y) => map.CreateGate(map, x, y, MapID.Forest, new Vector2(20, 20)) },
    };

    #endregion

    private GameManager _gameManager;
    private List<LivingEntity> _loadedEntity = new();
    private Color[,] _loadedPixels;

    public List<LivingEntity> LoadedEntity
    {
        get => _loadedEntity;
        set => _loadedEntity = value;
    }
    public string LastLoadedMap { get; set; } = Maps[MapID.Lobby];
    public MapID CurrentLoadedMap { get; set; }

    private bool _hasToLoadEntity = false;
    private int _height;
    private int _width;
 
    public void LoadLevel(MapID levelName, bool isSavable = true)
    {
        CurrentLoadedMap = levelName;
        if (isSavable)
            LastLoadedMap = Maps[levelName];
        _hasToLoadEntity = true;
        
        LoadAllMap(File.ReadAllLines(Maps[levelName]));

    }

    public void LoadLevelFromMemory()
    {

        _hasToLoadEntity = false;
        
        LoadAllMap(File.ReadAllLines(LastLoadedMap));
        
    }

    private void LoadAllMap(string[] lines)
    {
        _gameManager = GameManager.Instance;
        _height = lines.Length;
        _width = lines[0].Length;

        _loadedEntity.Clear();
        _loadedPixels = new Color[_height, _width];
        
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                if (x >= _width) continue;
                if (y >= _height) continue;
                if (!TilesReader.ContainsKey(lines[y][x]))
                {
                    Debug.Error(lines[y][x] + " at position " + x + ", " + y + " was not found");
                    continue;
                }
                TileType currentType = TilesReader[lines[y][x]];
                Pixel pixel = TilesAction[currentType].Invoke(this, _gameManager, x, y);
                _gameManager.GameConsole.GetPixel(x, y).IsWalkable = pixel.IsWalkable;
                _gameManager.GameConsole.Draw(x, y, pixel.Data, false, pixel.ForegroundColor, pixel.BackgroundColor);
                _loadedPixels[y, x] = pixel.BackgroundColor;
            }
        }
    }

    public Color? GetDefaultPixel(int x, int y)
    {
        if (_loadedPixels == null) 
            return null;
        if (y > _loadedPixels.Length || x > _loadedPixels.GetLength(0) || y < 0 || x < 0)
            return null;
        return _loadedPixels[y, x];
    }
    
}