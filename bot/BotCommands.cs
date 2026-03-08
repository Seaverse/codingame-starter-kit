namespace bot;

/// <summary>
/// Pairs an agent with a command to be executed
/// </summary>
public record AgentCommand(int AgentId, BotCommand Command);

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