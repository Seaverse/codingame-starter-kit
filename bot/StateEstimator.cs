namespace bot;

/// <summary>
/// Estimates the quality of a game state by calculating how well we're targeting the wettest enemies.
/// Lower score is better (we want to maximize enemy wetness / damage dealt).
/// </summary>
public class StateEstimator : IEstimator<State>
{
    public double GetScore(State state)
    {
        if (state.MyAgents.Count == 0)
            return double.MaxValue;

        // Get all enemies
        var enemies = state.AllAgents
            .Where(a => state.MyAgents.All(y => y.AgentId != a.AgentId))
            .ToList();

        if (!enemies.Any())
            return 0; // No enemies, perfect state

        // Score based on how much damage we can deal to the wettest enemies
        double score = 0;

        foreach (var myAgent in state.MyAgents)
        {
            // Find the wettest enemy
            var wettestEnemy = enemies.OrderByDescending(e => e.Wetness).FirstOrDefault();

            if (wettestEnemy != null)
            {
                // Closer distance to wettest enemy is better (lower score)
                var distance = ManhattanDistance(myAgent.X, myAgent.Y, wettestEnemy.X, wettestEnemy.Y);
                score += distance;
            }
        }

        // Also penalize based on total enemy health (wetness inversely proportional to danger)
        var totalEnemyWetness = enemies.Sum(e => e.Wetness);
        score -= totalEnemyWetness * 0.01; // Small penalty for enemies not being damaged enough

        return score;
    }

    private int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    public override string ToString() => "StateEstimator (shoot wettest enemies)";
}
