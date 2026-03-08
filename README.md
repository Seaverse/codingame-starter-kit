# starter-kit
Starter kit for writing bots for CodinGame.com

### Usage Instructions

1. Create a copy of this repository for a specific game.
2. Write your code in the bot project.
3. Start by copying the input parsing code from the CodinGame template into StateReader: 
	initial state input goes into ReadStateInit, and round-by-round input goes into ReadState.
4. Describe bot commands in BotCommands.cs
5. Write the algorithm in Solver.cs
6. Make builder the startup project. It assembles all bot and lib files into a single file and copies its contents to the clipboard on each run.
7. Run tests in the tests project. Each round, your bot will write the input state to StdErr in a compact format that you can copy and transfer to tests.
8. Look for generic algorithms in lib.
9. After the contest ends, format any new generic utilities that could be added to lib as a pull request to this repository. 
Don't submit implementations of generic search algorithms, only helper primitives that might be useful in the future.


## What's Here?

###  General Solution Architecture

1. ISolver — general abstraction for search algorithms.
2. State — game state, StateInit — the immutable part of the state that's provided before the game starts.
3. StateReader — reads State and StateInit.
4. App — entry point. Creates the Solver, manages input and output.

### ISolver

The abstraction allows you to combine different solvers with each other. Some solvers need another solver to work.
You can create wrapper solvers. For example, this is how you can add logging of the 10 best solutions found to any solver:

`var solver = new MyCustomSolver(new SomeOtherSolver(...), ...).WithLogging(bestSolutionsCountToLog: 10);`

It's better to add many features not to a specific solver, but as a wrapper that can be applied to any solvers in the future.

The project implements several base classes for algorithms: greedy algorithm, random search, and hill climbing.

ISolver returns solutions. Each solution has debug information that typically helps with debugging:

1. The time and iteration number on which the solution was found.
2. The number of improvements made to the found solution (not meaningful for all search algorithms, but it is for HillClimbing and MonteCarlo)
3. The name of the solver (ISolver.ShortName) that found the solution (useful when you start combining solvers)

Additionally, already-implemented solvers collect statistics throughout the game about their work and return a string representation of this statistics in ToString.

### Base Record for Bot Commands

In different CG contests, the commands you give the bot follow the same pattern.
Therefore, there is a common BotCommand class for all commands that implements command formatting to a string for you.
You only need to define your command class with public fields or properties like this:

```
    // MOVE X Y
    public record Move(V Destination) : BotCommand;

    // WAIT
    public record Wait : BotCommand;

    // USE BOOSTER
	public class UseCommand(Bonus bonus) : BotCommand

```

### StatValue

Register observed values of a random variable in a StatValue object, and it will calculate the expected value, standard deviation, confidence interval for the expected value, etc.

### Vector

To keep code that heavily manipulates vectors from being cumbersome, the vector class is super-short: V.
It implements all standard operations on 2D integer vectors.

One unusual feature is calculating the time to collision with another object towards which we're moving with a given speed: `double GetCollisionTime(V speed, V obstacle, double radius)`

Sometimes you need a non-integer vector. For this, there's an analogous VD class.

### Extension Methods

Many small utilities come in handy constantly in many games. They are collected in the Extensions.cs file and implemented as extension methods.

### MaxHeap

Binary heap. It's not in net5, but is needed in some algorithms. It will probably become unnecessary when CodingGame upgrades to net6 with its PriorityQueue.

## What Do You Use Often?

1. Architecture: App + State + StateReader + Countdown + Solver + BotCommand — you always end up using these.
2. StatValue, V, VD, and some extension methods are often useful.
3. ISolver and its ready-made implementations — applicable in not every contest. But when they fit, you immediately get a lot of debug information out of the box.
