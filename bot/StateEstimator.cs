namespace bot;

/// <summary>
/// Estimates the quality of a game state by calculating how close agents are to their targets.
/// Lower score is better (we want to minimize distance).
/// </summary>
public class StateEstimator : IEstimator<State>
{
    private readonly V[] targetPositions = { new V(6, 1), new V(6, 3) };

    public double GetScore(State state)
    {
        if (state.MyAgents.Count == 0)
            return double.MaxValue;

        // Calculate total distance of all agents to nearest targets
        double totalDistance = 0;
        foreach (var agent in state.MyAgents)
        {
            var nearestDistance = targetPositions
                .Min(target => ManhattanDistance(agent.X, agent.Y, target.X, target.Y));
            totalDistance += nearestDistance;
        }

        return totalDistance;
    }

    private int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    public override string ToString() => "StateEstimator (minimize distance)";
}
