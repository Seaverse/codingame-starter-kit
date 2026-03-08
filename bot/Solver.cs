namespace bot;

/// <summary>
/// Solver using greedy algorithm to shoot the wettest enemy.
/// Evaluates different shooting targets and selects the best one based on state estimation.
/// </summary>
public class Solver : AbstractGreedySolver<State, IEnumerable<AgentCommand>>
{
    private StateInit init;

    public Solver(StateInit init, Random random) : base(new StateEstimator(), random)
    {
        this.init = init;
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

    /// <summary>
    /// Generates all possible command sequences for the current state.
    /// For each agent, finds the wettest enemy and shoots them.
    /// </summary>
    protected override IEnumerable<IEnumerable<AgentCommand>> GetMoves(State state)
    {
        if (state.MyAgents.Count == 0)
            yield break;

        var commands = new List<AgentCommand>();

        // Sort agents by AgentId to ensure consistent ordering
        var sortedAgents = state.MyAgents.OrderBy(a => a.AgentId).ToList();

        // Get all enemy agents (those not controlled by us)
        var myAgentIds = new HashSet<int>(state.MyAgents.Select(a => a.AgentId));
        var enemies = state.AllAgents.Where(a => !myAgentIds.Contains(a.AgentId)).ToList();

        // If no enemies, just wait
        if (!enemies.Any())
        {
            foreach (var agent in sortedAgents)
            {
                commands.Add(new AgentCommand(agent.AgentId, new Wait()));
            }
            yield return commands.OrderBy(c => c.AgentId);
            yield break;
        }

        // For each of your agents, shoot the wettest enemy
        foreach (var agent in sortedAgents)
        {
            var command = GetShootCommand(agent, enemies);
            commands.Add(new AgentCommand(agent.AgentId, command));
        }

        yield return commands.OrderBy(c => c.AgentId);
    }

    /// <summary>
    /// Applies a set of commands to the state and returns the resulting state.
    /// Updates agent positions and calculates damage from shots.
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

            // Apply movement
            if (command?.Command is Move move)
            {
                newAgent.X = move.Destination.X;
                newAgent.Y = move.Destination.Y;
            }

            newState.AllAgents.Add(newAgent);
        }

        // Apply damage from shots
        foreach (var command in commandList)
        {
            if (command.Command is Shoot shoot)
            {
                var shooter = state.AllAgents.FirstOrDefault(a => a.AgentId == command.AgentId);
                var target = newState.AllAgents.FirstOrDefault(a => a.AgentId == shoot.AgentId);

                if (shooter != null && target != null && shooter.Cooldown == 0 && init != null)
                {
                    var distance = ManhattanDistance(shooter.X, shooter.Y, target.X, target.Y);
                    var shooterData = init.Agents.FirstOrDefault(a => a.AgentId == shooter.AgentId);

                    if (shooterData != null)
                    {
                        var damage = CalculateDamage(distance, shooterData);
                        target.Wetness += damage;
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

        return newState;
    }

    private BotCommand GetShootCommand(AgentState agent, List<AgentState> enemies)
    {
        // Can't shoot if cooldown is active
        if (agent.Cooldown > 0)
            return new Wait();

        // Find the wettest enemy
        var wettestEnemy = enemies.OrderByDescending(e => e.Wetness).FirstOrDefault();

        if (wettestEnemy == null)
            return new Wait();

        // Shoot the wettest enemy
        return new Shoot(wettestEnemy.AgentId);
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