namespace bot;

public static class StateReader
{
    public static State ReadState(this ConsoleReader reader)
    {
        var init = reader.ReadInit();
        return reader.ReadState(init);
    }
        
    // ReSharper disable once InconsistentNaming
    public static State ReadState(this ConsoleReader Console, StateInit init)
    {
        var state = new State();

        // Read total number of agents remaining in the game
        int agentCount = Console.ReadNum();

        // Read each agent's current state
        for (int i = 0; i < agentCount; i++)
        {
            var nums = Console.ReadNums();
            var agent = new AgentState
            {
                AgentId = nums[0],
                X = nums[1],
                Y = nums[2],
                Cooldown = nums[3],
                SplashBombs = nums[4],
                Wetness = nums[5]
            };
            state.AllAgents.Add(agent);
        }

        // Read number of agents controlled by the player
        int myAgentCount = Console.ReadNum();

        // Populate the player's agents list
        for (int i = 0; i < myAgentCount; i++)
        {
            state.MyAgents.Add(state.AllAgents.FirstOrDefault(a => a.AgentId == init.Agents[i].AgentId)!);
        }

        return state;
    }

    // ReSharper disable once InconsistentNaming
    public static StateInit ReadInit(this ConsoleReader Console)
    {
        var init = new StateInit();

        // Read player ID
        init.MyId = Console.ReadNum();

        // Read agent data count
        int agentDataCount = Console.ReadNum();

        // Read each agent's initial data
        for (int i = 0; i < agentDataCount; i++)
        {
            var nums = Console.ReadNums();
            init.Agents.Add(new AgentData
            {
                AgentId = nums[0],
                Player = nums[1],
                ShootCooldown = nums[2],
                OptimalRange = nums[3],
                SoakingPower = nums[4],
                SplashBombs = nums[5]
            });
        }

        // Read grid dimensions
        var dimensions = Console.ReadNums();
        init.GridWidth = dimensions[0];
        init.GridHeight = dimensions[1];

        // Read tile data - each row is on a single line with all tiles for that row
        for (int i = 0; i < init.GridHeight; i++)
        {
            var nums = Console.ReadNums();
            for (int j = 0; j < init.GridWidth; j++)
            {
                var tile = new Tile
                {
                    X = nums[3 * j],
                    Y = nums[3 * j + 1],
                    TileType = nums[3 * j + 2]
                };
                init.Tiles.Add(tile);
            }
        }

        return init;
    }
}