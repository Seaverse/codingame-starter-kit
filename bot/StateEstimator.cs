namespace bot;

/// <summary>
/// Estimates the quality of a game state.
/// Higher score is better: no enemies = max score, wetter enemies = higher score.
/// Tiebreakers: prefer spread fire and wetting enemies close to our agents.
/// </summary>
public class StateEstimator : IEstimator<State>
{
    public double GetScore(State state)
    {
        if (state.MyAgents.Count == 0)
            return 0;

        var enemies = state.AllAgents
            .Where(a => state.MyAgents.All(y => y.AgentId != a.AgentId))
            .ToList();

        if (!enemies.Any())
            return double.MaxValue; // No enemies = perfect state

        // Primary: maximize enemy wetness, minimize my wetness
        var totalEnemyWetness = enemies.Sum(e => (double)e.Wetness);
        var totalMyWetness = state.MyAgents.Sum(a => (double)a.Wetness);
        var score = totalEnemyWetness - totalMyWetness;

        // Tiebreaker 1: prefer spreading damage across more enemies
        var wetEnemyCount = enemies.Count(e => e.Wetness > 0);
        score += wetEnemyCount * 0.01;

        // Tiebreaker 2: prefer wetting enemies that are close to our agents
        foreach (var myAgent in state.MyAgents)
        {
            var closestWetEnemy = enemies
                .Where(e => e.Wetness > 0)
                .OrderBy(e => ManhattanDistance(myAgent.X, myAgent.Y, e.X, e.Y))
                .FirstOrDefault();

            if (closestWetEnemy != null)
            {
                var dist = ManhattanDistance(myAgent.X, myAgent.Y, closestWetEnemy.X, closestWetEnemy.Y);
                score += closestWetEnemy.Wetness * 0.001 / (1 + dist);
            }
        }

        return score;
    }

    private int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    public override string ToString() => "StateEstimator (maximize enemy wetness)";
}
