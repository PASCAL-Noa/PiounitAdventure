namespace PiounitAdventure;

public class BattlePattern
{
    public List<Mob> Entities { get; private set; }

    public BattlePattern(List<Mob> entities)
    {
        Entities = entities;
    }
}