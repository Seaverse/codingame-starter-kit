namespace bot;

/// <summary>
/// Solver using greedy algorithm to move agents toward their targets.
/// Evaluates different command combinations and selects the best one based on state estimation.
/// </summary>
public class Solver : AbstractGreedySolver<State, IEnumerable<AgentCommand>>
{
    private readonly V[] targetPositions = { new V(6, 1), new V(6, 3) };

    public Solver(Random random) : base(new StateEstimator(), random)
    {
    }

    public Solver() : this(new Random())
    {
    }

    public override string ToString() => ShortName;

    /// <summary>
    /// Generates all possible command sequences for the current state.
    /// For now, we generate one greedy solution (closest target assignment).
    /// </summary>
    protected override IEnumerable<IEnumerable<AgentCommand>> GetMoves(State state)
    {
        if (state.MyAgents.Count == 0)
            yield break;

        var targetLoadCount = new int[targetPositions.Length];
        var commands = new List<AgentCommand>();

        // Sort agents by AgentId to ensure consistent ordering
        var sortedAgents = state.MyAgents.OrderBy(a => a.AgentId).ToList();

        foreach (var agent in sortedAgents)
        {
            // Find the best target for this agent using greedy assignment
            int bestTargetIndex = Range(0, targetPositions.Length)
                .MinBy(t =>
                {
                    var target = targetPositions[t];
                    var distance = ManhattanDistance(agent.X, agent.Y, target.X, target.Y);
                    // Prioritize by: 1) distance, 2) load balance
                    return (distance, targetLoadCount[t]);
                });

            targetLoadCount[bestTargetIndex]++;
            var command = GetMoveCommand(agent, targetPositions[bestTargetIndex]);
            commands.Add(new AgentCommand(agent.AgentId, command));
        }

        yield return commands.OrderBy(c => c.AgentId);
    }

    /// <summary>
    /// Applies a set of commands to the state and returns the resulting state.
    /// </summary>
    protected override State ApplyMove(State state, IEnumerable<AgentCommand> commands)
    {
        var newState = new State();

        // Copy all agents to the new state with updated positions
        foreach (var agent in state.AllAgents)
        {
            var command = commands.FirstOrDefault(c => c.AgentId == agent.AgentId);
            var newAgent = new AgentState
            {
                AgentId = agent.AgentId,
                X = agent.X,
                Y = agent.Y,
                Cooldown = agent.Cooldown,
                SplashBombs = agent.SplashBombs,
                Wetness = agent.Wetness
            };

            if (command?.Command is Move move)
            {
                newAgent.X = move.Destination.X;
                newAgent.Y = move.Destination.Y;
            }

            newState.AllAgents.Add(newAgent);
        }

        // Update MyAgents list
        foreach (var agent in state.MyAgents)
        {
            newState.MyAgents.Add(newState.AllAgents.First(a => a.AgentId == agent.AgentId));
        }

        return newState;
    }

    private BotCommand GetMoveCommand(AgentState agent, V target)
    {
        // Check if agent reached the target
        if (agent.X == target.X && agent.Y == target.Y)
            return new Wait();

        // Move towards target
        int nextX = agent.X;
        int nextY = agent.Y;

        if (agent.X < target.X)
            nextX++;
        else if (agent.X > target.X)
            nextX--;

        if (agent.Y < target.Y)
            nextY++;
        else if (agent.Y > target.Y)
            nextY--;

        return new Move(new V(nextX, nextY));
    }

    private int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }
}