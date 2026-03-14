namespace bot;

/// <summary>
/// Solver using greedy algorithm to shoot the wettest enemy.
/// Evaluates different shooting targets and selects the best one based on state estimation.
/// </summary>
public class Solver : AbstractGreedySolver<State, IEnumerable<AgentCommand>>
{
    private readonly Random random;
    private StateInit init;

    public Solver(StateInit init, Random random) : base(new StateEstimator(), random)
    {
        this.init = init;
        this.random = random;
    }

    public Solver(StateInit init) : this(init, new Random())
    {
    }

    public Solver() : this(null, new Random())
    {
    }

    public override string ToString() => ShortName;

    public void SetInit(StateInit init)
    {
        this.init = init;
    }

    private static readonly (int dx, int dy)[] Directions = { (0, -1), (0, 1), (-1, 0), (1, 0) };

    /// <summary>
    /// Generates all command sequences by enumerating valid adjacent moves and target combinations.
    /// For each combination of agent moves × enemy targets, a solution is evaluated.
    /// </summary>
    protected override IEnumerable<IEnumerable<AgentCommand>> GetMoves(State state)
    {
        if (state.MyAgents.Count == 0)
            yield break;

        var myAgentIds = new HashSet<int>(state.MyAgents.Select(a => a.AgentId));
        var enemies = state.AllAgents.Where(a => !myAgentIds.Contains(a.AgentId)).ToList();

        if (!enemies.Any())
        {
            yield return state.MyAgents
                .Select(a => new AgentCommand(a.AgentId, new Wait()))
                .OrderBy(c => c.AgentId);
            yield break;
        }

        // Get all valid moves for each agent (wait + valid adjacent cells)
        var agentValidMoves = state.MyAgents
            .Select(a => (Agent: a, Moves: GetValidMoves(a)))
            .ToList();

        // Generate all move combinations across agents
        var moveCombinations = GetMoveCombinations(agentValidMoves, 0);

        foreach (var moveCombination in moveCombinations)
        {
            // For each agent, determine valid enemies based on moved position and optimal range
            var agentEnemies = new Dictionary<int, List<AgentState>>();
            foreach (var (agent, moveCmd) in moveCombination)
            {
                var movedX = agent.X;
                var movedY = agent.Y;
                if (moveCmd is Move move)
                {
                    movedX = move.Destination.X;
                    movedY = move.Destination.Y;
                }

                var agentData = init?.Agents.FirstOrDefault(a => a.AgentId == agent.AgentId);
                var optimalRange = agentData?.OptimalRange ?? int.MaxValue;

                // Only target enemies within optimal range from the moved position
                var reachableEnemies = enemies
                    .Where(e => ManhattanDistance(movedX, movedY, e.X, e.Y) <= optimalRange)
                    .ToList();

                // Fall back to all enemies if none are within optimal range
                agentEnemies[agent.AgentId] = reachableEnemies.Any() ? reachableEnemies : enemies;
            }

            // Generate per-agent target combinations using filtered enemies
            var targetCombinations = GetFilteredTargetCombinations(
                moveCombination.Select(m => m.Agent).ToList(), agentEnemies);

            foreach (var targetMap in targetCombinations)
            {
                var commands = new List<AgentCommand>();
                foreach (var (agent, moveCmd) in moveCombination)
                {
                    var shootCmd = GetShootCommand(agent, targetMap[agent.AgentId]);

                    var agentCommand = (moveCmd, shootCmd) switch
                    {
                        (Move move, Shoot shoot) => new AgentCommand(agent.AgentId, move, shoot),
                        (Move move, _)           => new AgentCommand(agent.AgentId, move),
                        (_, Shoot shoot)         => new AgentCommand(agent.AgentId, shoot),
                        _                        => new AgentCommand(agent.AgentId, new Wait())
                    };

                    commands.Add(agentCommand);
                }

                yield return commands.OrderBy(c => c.AgentId);
            }
        }
    }

    /// <summary>
    /// Applies a set of commands to the state and returns the resulting state.
    /// Updates agent positions and calculates damage from shots.
    /// Handles Run & Gun: MOVE is applied first, then SHOOT from new position.
    /// Takes into account cover protection for damage reduction.
    /// </summary>
    protected override State ApplyMove(State state, IEnumerable<AgentCommand> commands)
    {
        var newState = new State();
        var commandList = commands.ToList();

        // Copy all agents to the new state
        foreach (var agent in state.AllAgents)
        {
            var command = commandList.FirstOrDefault(c => c.AgentId == agent.AgentId);
            var newAgent = new AgentState
            {
                AgentId = agent.AgentId,
                X = agent.X,
                Y = agent.Y,
                Cooldown = Math.Max(0, agent.Cooldown - 1),
                SplashBombs = agent.SplashBombs,
                Wetness = agent.Wetness
            };

            // Apply movement first (for Run & Gun mechanics)
            if (command != null)
            {
                var moveCmd = command.Commands.OfType<Move>().FirstOrDefault();
                if (moveCmd != null)
                {
                    newAgent.X = moveCmd.Destination.X;
                    newAgent.Y = moveCmd.Destination.Y;
                }
            }

            newState.AllAgents.Add(newAgent);
        }

        // Apply damage from shots (after movement, so damage calculated from new position)
        foreach (var command in commandList)
        {
            var shootCmd = command.Commands.OfType<Shoot>().FirstOrDefault();
            if (shootCmd != null)
            {
                var shooter = newState.AllAgents.FirstOrDefault(a => a.AgentId == command.AgentId);
                var target = newState.AllAgents.FirstOrDefault(a => a.AgentId == shootCmd.AgentId);

                if (shooter != null && target != null && shooter.Cooldown == 0 && init != null)
                {
                    var distance = ManhattanDistance(shooter.X, shooter.Y, target.X, target.Y);
                    var shooterData = init.Agents.FirstOrDefault(a => a.AgentId == shooter.AgentId);

                    if (shooterData != null)
                    {
                        var baseDamage = CalculateDamage(distance, shooterData);

                        // Apply cover protection if target has cover
                        var coverProtection = GetCoverProtection(target, shooter, state);
                        var finalDamage = (int)(baseDamage * (1.0 - coverProtection));

                        target.Wetness += finalDamage;
                    }
                }
            }
        }

        // Update MyAgents list
        foreach (var agent in state.MyAgents)
        {
            var myAgent = newState.AllAgents.First(a => a.AgentId == agent.AgentId);
            newState.MyAgents.Add(myAgent);
        }

        // Simulate enemy shots: each enemy shoots at the nearest ally
        if (init != null)
        {
            var myAgentIds = new HashSet<int>(newState.MyAgents.Select(a => a.AgentId));
            var enemies = newState.AllAgents.Where(a => !myAgentIds.Contains(a.AgentId)).ToList();

            foreach (var enemy in enemies)
            {
                if (enemy.Cooldown > 0)
                    continue;

                var enemyData = init.Agents.FirstOrDefault(a => a.AgentId == enemy.AgentId);
                if (enemyData == null)
                    continue;

                // Find the nearest ally
                var nearestAlly = newState.MyAgents
                    .OrderBy(a => ManhattanDistance(enemy.X, enemy.Y, a.X, a.Y))
                    .FirstOrDefault();

                if (nearestAlly == null)
                    continue;

                var distance = ManhattanDistance(enemy.X, enemy.Y, nearestAlly.X, nearestAlly.Y);
                var baseDamage = CalculateDamage(distance, enemyData);

                // Apply cover protection for the ally
                var coverProtection = GetCoverProtection(nearestAlly, enemy, state);
                var finalDamage = (int)(baseDamage * (1.0 - coverProtection));

                nearestAlly.Wetness += finalDamage;
            }
        }

        return newState;
    }

    /// <summary>
    /// Determines the cover protection factor for a target agent (0.0 to 0.75).
    /// Cover type 1: 50% protection (0.50)
    /// Cover type 2: 75% protection (0.75)
    /// </summary>
    private double GetCoverProtection(AgentState target, AgentState shooter, State state)
    {
        if (init == null)
            return 0.0;

        double maxProtection = 0.0;

        // Check only tiles orthogonally adjacent to target
        var adjacentTiles = init.Tiles.Where(t => IsOrthogonallyAdjacent(target.X, target.Y, t.X, t.Y)).ToList();

        foreach (var tile in adjacentTiles)
        {
            if (tile.TileType == 0)
                continue; // No cover on empty tiles

            // Check if shot comes from opposite side of cover
            if (!IsShotFromOppositeSide(shooter.X, shooter.Y, target.X, target.Y, tile.X, tile.Y))
                continue;

            // Calculate protection based on tile type
            double protection = tile.TileType == 1 ? 0.50 : 0.75; // Type 1: 50%, Type 2: 75%

            // Keep highest protection
            maxProtection = Math.Max(maxProtection, protection);
        }

        return maxProtection;
    }

    /// <summary>
    /// Checks if two positions are orthogonally adjacent (up, down, left, right).
    /// </summary>
    private bool IsOrthogonallyAdjacent(int x1, int y1, int x2, int y2)
    {
        return (Math.Abs(x1 - x2) + Math.Abs(y1 - y2)) == 1;
    }

    /// <summary>
    /// Checks if cover is between the shooter and target.
    /// Cover protects when it's positioned between them on the relevant axis.
    /// </summary>
    private bool IsShotFromOppositeSide(int shooterX, int shooterY, int targetX, int targetY, int coverX, int coverY)
    {
        // Check if cover is between shooter and target on the horizontal axis
        bool coverBetweenHorizontally = (shooterX < coverX && coverX < targetX) || 
                                        (targetX < coverX && coverX < shooterX);

        // Check if cover is between shooter and target on the vertical axis
        bool coverBetweenVertically = (shooterY < coverY && coverY < targetY) || 
                                      (targetY < coverY && coverY < shooterY);

        // Cover protects if it's between them on either axis
        return coverBetweenHorizontally || coverBetweenVertically;
    }

    /// <summary>
    /// Generates all combinations of enemy targets for each agent.
    /// Each combination is a dictionary mapping agentId → target enemy.
    /// </summary>
    private List<Dictionary<int, AgentState>> GetTargetCombinations(List<AgentState> agents, List<AgentState> enemies)
    {
        var agentEnemies = agents.ToDictionary(a => a.AgentId, _ => enemies);
        return GetFilteredTargetCombinations(agents, agentEnemies);
    }

    /// <summary>
    /// Generates target combinations where each agent has its own filtered enemy list.
    /// </summary>
    private List<Dictionary<int, AgentState>> GetFilteredTargetCombinations(
        List<AgentState> agents, Dictionary<int, List<AgentState>> agentEnemies)
    {
        var results = new List<Dictionary<int, AgentState>>();
        GenerateFilteredCombinations(agents, agentEnemies, 0, new Dictionary<int, AgentState>(), results);
        return results;
    }

    private void GenerateFilteredCombinations(
        List<AgentState> agents, Dictionary<int, List<AgentState>> agentEnemies,
        int agentIndex, Dictionary<int, AgentState> current,
        List<Dictionary<int, AgentState>> results)
    {
        if (agentIndex == agents.Count)
        {
            results.Add(new Dictionary<int, AgentState>(current));
            return;
        }

        var agent = agents[agentIndex];
        foreach (var enemy in agentEnemies[agent.AgentId])
        {
            current[agent.AgentId] = enemy;
            GenerateFilteredCombinations(agents, agentEnemies, agentIndex + 1, current, results);
        }
    }

    /// <summary>
    /// Returns all valid moves for an agent: Wait + valid adjacent cells.
    /// </summary>
    private List<BotCommand> GetValidMoves(AgentState agent)
    {
        var moves = new List<BotCommand> { new Wait() };
        foreach (var (dx, dy) in Directions)
        {
            var newX = agent.X + dx;
            var newY = agent.Y + dy;
            if (IsValidPosition(newX, newY))
                moves.Add(new Move(new V(newX, newY)));
        }
        return moves;
    }

    /// <summary>
    /// Recursively generates all combinations of moves across agents.
    /// </summary>
    private List<List<(AgentState Agent, BotCommand MoveCmd)>> GetMoveCombinations(
        List<(AgentState Agent, List<BotCommand> Moves)> agentValidMoves, int index)
    {
        var results = new List<List<(AgentState Agent, BotCommand MoveCmd)>>();
        if (index == agentValidMoves.Count)
        {
            results.Add(new List<(AgentState, BotCommand)>());
            return results;
        }

        var (agent, moves) = agentValidMoves[index];
        var subCombinations = GetMoveCombinations(agentValidMoves, index + 1);

        foreach (var move in moves)
        {
            foreach (var sub in subCombinations)
            {
                var combo = new List<(AgentState, BotCommand)> { (agent, move) };
                combo.AddRange(sub);
                results.Add(combo);
            }
        }

        return results;
    }

    /// <summary>
    /// Returns true if the position is within the grid and on an empty tile (type 0).
    /// </summary>
    private bool IsValidPosition(int x, int y)
    {
        if (init == null)
            return true;

        if (x < 0 || x >= init.GridWidth || y < 0 || y >= init.GridHeight)
            return false;

        var tile = init.Tiles.FirstOrDefault(t => t.X == x && t.Y == y);
        return tile == null || tile.TileType == 0;
    }

    /// <summary>
    /// Returns a Shoot command against a specific target, or Wait if on cooldown.
    /// </summary>
    private BotCommand GetShootCommand(AgentState agent, AgentState targetEnemy)
    {
        if (agent.Cooldown > 0)
            return new Wait();

        return new Shoot(targetEnemy.AgentId);
    }

    /// <summary>
    /// Calculates damage based on distance and shooter's stats.
    /// Damage = soakingPower
    /// If distance > optimalRange: damage /= 2
    /// If distance > 2 * optimalRange: damage = 0
    /// </summary>
    private int CalculateDamage(int distance, AgentData shooterData)
    {
        var baseDamage = shooterData.SoakingPower;

        // If distance exceeds optimal range, halve the damage
        if (distance > shooterData.OptimalRange)
            baseDamage /= 2;

        // If distance exceeds 2x optimal range, no damage
        if (distance > 2 * shooterData.OptimalRange)
            baseDamage = 0;

        return baseDamage;
    }

    private int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }
}