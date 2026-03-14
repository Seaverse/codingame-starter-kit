namespace bot;

/// <summary>
/// Pairs an agent with one or more commands to be executed.
/// Multiple commands are executed in order (e.g., MOVE then SHOOT).
/// </summary>
public record AgentCommand(int AgentId, params BotCommand[] Commands)
{
    /// <summary>
    /// Helper property to get the first command (for backward compatibility).
    /// </summary>
    public BotCommand Command => Commands.FirstOrDefault();

    /// <summary>
    /// Format commands for output: agentId;command1;command2;...
    /// </summary>
    public override string ToString()
    {
        var commandStrings = Commands.Select(c => c.ToString());
        return $"{AgentId};{string.Join(";", commandStrings)}";
    }
}

/// <summary>
/// Move an agent to the specified coordinates
/// </summary>
public record Move(V Destination) : BotCommand;

/// <summary>
/// Wait - agent takes no action this turn
/// </summary>
public record Wait : BotCommand;

/// <summary>
/// Shoot at the agent with the specified ID
/// </summary>
public record Shoot(int AgentId) : BotCommand;

/// <summary>
/// Throw a water bomb at the specified coordinates
/// </summary>
public record Throw(V Position) : BotCommand;

/// <summary>
/// Hunker down to receive 25% damage reduction this turn
/// </summary>
public record HunkerDown : BotCommand;

/// <summary>
/// Send a debug message that appears above the agent in the visualizer
/// </summary>
public record Message(string Text) : BotCommand;