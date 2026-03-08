namespace bot;

public class StateInit
{
    public int MyId { get; set; }
    public List<AgentData> Agents { get; set; } = new();
    public int GridWidth { get; set; }
    public int GridHeight { get; set; }
    public List<Tile> Tiles { get; set; } = new();
}

public class State
{
    public List<AgentState> AllAgents { get; set; } = new();
    public List<AgentState> MyAgents { get; set; } = new();
}

public class AgentState
{
    public int AgentId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Cooldown { get; set; }
    public int SplashBombs { get; set; }
    public int Wetness { get; set; }
}

public class AgentData
{
    public int AgentId { get; set; }
    public int Player { get; set; }
    public int ShootCooldown { get; set; }
    public int OptimalRange { get; set; }
    public int SoakingPower { get; set; }
    public int SplashBombs { get; set; }
}

public class Tile
{
    public int X { get; set; }
    public int Y { get; set; }
    public int TileType { get; set; }
}