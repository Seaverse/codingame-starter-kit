using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace bot
{
    [TestFixture]
    public class StateTests
    {
        /*
         * How to debug the algorithm:
         *
         * After each turn, ConsoleReader writes all input to the debug output, where line breaks are replaced with "|"
         * for convenience. This results in one line that is convenient to copy from the CG interface and paste into
         * this test. Similarly, do the same with initialization data that is entered before the first turn.
         *
         * If you can see in the CG interface how your algorithm makes a strange move, you can quickly copy the input
         * data, paste it into this test, and thus reproduce the problem in controlled conditions.
         * Then you can debug the problem in the usual ways in the IDE.
         */
        [TestCase(
            "0|2|1 0 0 6 24 0|2 0 0 6 24 0|8 5|0 0 0 1 0 0 2 0 0 3 0 0 4 0 0 5 0 0 6 0 0 7 0 0|0 1 0 1 1 0 2 1 0 3 1 0 4 1 0 5 1 0 6 1 0 7 1 0|0 2 0 1 2 0 2 2 0 3 2 0 4 2 0 5 2 0 6 2 0 7 2 0|0 3 0 1 3 0 2 3 0 3 3 0 4 3 0 5 3 0 6 3 0 7 3 0|0 4 0 1 4 0 2 4 0 3 4 0 4 4 0 5 4 0 6 4 0 7 4 0",
            "2|1 0 0 0 0 0|2 0 4 0 0 0|2")]
        public void Solve_InitialPositions(string initInput, string stepInput)
        {
            var reader = new ConsoleReader(initInput + "|" + stepInput);
            var init = reader.ReadInit();
            var state = reader.ReadState(init);

            // Assert initialization data (from ReadInit)
            Assert.That(init.MyId, Is.EqualTo(0), "MyId should be 0");
            Assert.That(init.Agents.Count, Is.EqualTo(2), "Should have 2 agents in init data");

            // Assert grid dimensions
            Assert.That(init.GridWidth, Is.EqualTo(8), "Grid width should be 8");
            Assert.That(init.GridHeight, Is.EqualTo(5), "Grid height should be 5");
            Assert.That(init.Tiles.Count, Is.EqualTo(40), "Should have 40 tiles (8x5)");

            // Assert agent initial data
            var initAgent1 = init.Agents.Find(a => a.AgentId == 1);
            Assert.That(initAgent1, Is.Not.Null, "Agent 1 should exist in init data");
            Assert.That(initAgent1.Player, Is.EqualTo(0), "Agent 1 should belong to player 0");
            Assert.That(initAgent1.ShootCooldown, Is.EqualTo(0), "Agent 1 shoot cooldown should be 0");
            Assert.That(initAgent1.OptimalRange, Is.EqualTo(6), "Agent 1 optimal range should be 6");
            Assert.That(initAgent1.SoakingPower, Is.EqualTo(24), "Agent 1 soaking power should be 24");
            Assert.That(initAgent1.SplashBombs, Is.EqualTo(0), "Agent 1 splash bombs should be 0");

            var initAgent2 = init.Agents.Find(a => a.AgentId == 2);
            Assert.That(initAgent2, Is.Not.Null, "Agent 2 should exist in init data");
            Assert.That(initAgent2.Player, Is.EqualTo(0), "Agent 2 should belong to player 0");
            Assert.That(initAgent2.ShootCooldown, Is.EqualTo(0), "Agent 2 shoot cooldown should be 0");
            Assert.That(initAgent2.OptimalRange, Is.EqualTo(6), "Agent 2 optimal range should be 6");
            Assert.That(initAgent2.SoakingPower, Is.EqualTo(24), "Agent 2 soaking power should be 24");
            Assert.That(initAgent2.SplashBombs, Is.EqualTo(0), "Agent 2 splash bombs should be 0");

            // Assert turn state data
            Assert.That(state.MyAgents.Count, Is.EqualTo(2), "Should have 2 my agents");
            Assert.That(state.AllAgents.Count, Is.EqualTo(2), "Should have 2 total agents");

            // Assert agent 1 state at turn
            var agent1 = state.AllAgents.Find(a => a.AgentId == 1);
            Assert.That(agent1, Is.Not.Null, "Agent 1 should exist");
            Assert.That(agent1.X, Is.EqualTo(0), "Agent 1 should be at X=0");
            Assert.That(agent1.Y, Is.EqualTo(0), "Agent 1 should be at Y=0");
            Assert.That(agent1.Cooldown, Is.EqualTo(0), "Agent 1 cooldown should be 0");
            Assert.That(agent1.SplashBombs, Is.EqualTo(0), "Agent 1 splash bombs should be 0");
            Assert.That(agent1.Wetness, Is.EqualTo(0), "Agent 1 wetness should be 0");

            // Assert agent 2 state at turn
            var agent2 = state.AllAgents.Find(a => a.AgentId == 2);
            Assert.That(agent2, Is.Not.Null, "Agent 2 should exist");
            Assert.That(agent2.X, Is.EqualTo(0), "Agent 2 should be at X=0");
            Assert.That(agent2.Y, Is.EqualTo(4), "Agent 2 should be at Y=4");
            Assert.That(agent2.Cooldown, Is.EqualTo(0), "Agent 2 cooldown should be 0");
            Assert.That(agent2.SplashBombs, Is.EqualTo(0), "Agent 2 splash bombs should be 0");
            Assert.That(agent2.Wetness, Is.EqualTo(0), "Agent 2 wetness should be 0");

            // Test solver produces valid moves for all agents
            var solver = new Solver(init);
            var countdown = new Countdown(1000); // 1 second timeout for testing
            var solutions = solver.GetSolutions(state, countdown).ToList();
            Assert.That(solutions.Count, Is.GreaterThan(0), "Solver should return at least one solution");

            var bestSolution = solutions.Last();
            Assert.That(bestSolution.Score, Is.GreaterThanOrEqualTo(0), "Best solution should have positive or zero score");

            var commands = bestSolution.Move.ToList();
            Assert.That(commands.Count, Is.EqualTo(2), "Solver should return commands for all 2 agents");

            // Verify commands are sorted by AgentId
            var sortedCommands = commands.OrderBy(c => c.AgentId).ToList();
            Assert.That(commands[0].AgentId, Is.EqualTo(sortedCommands[0].AgentId), "Commands should be sorted by AgentId");
            Assert.That(commands[1].AgentId, Is.EqualTo(sortedCommands[1].AgentId), "Commands should be sorted by AgentId");

            // Verify command types and output format
            var outputLines = new List<string>();
            foreach (var agentCommand in commands)
            {
                Assert.That(agentCommand.AgentId, Is.GreaterThan(0), "Agent ID should be positive");
                Assert.That(agentCommand.Commands.Length, Is.GreaterThan(0), "Should have at least one command");

                var outputLine = agentCommand.ToString();
                outputLines.Add(outputLine);
                Assert.That(outputLine, Does.Contain(";"), "Output format should contain semicolon separator");
            }

            Console.WriteLine($"Best solution score: {bestSolution.Score}");
            Console.WriteLine($"Output format:");
            foreach (var line in outputLines)
            {
                Console.WriteLine($"  {line}");
            }
        }

        [TestCase(
            "0|3|1 0 0 6 24 0|2 1 0 6 20 0|3 1 0 6 20 0|8 5|0 0 0 1 0 0 2 0 0 3 0 0 4 0 0 5 0 0 6 0 0 7 0 0|0 1 0 1 1 0 2 1 0 3 1 0 4 1 0 5 1 0 6 1 0 7 1 0|0 2 0 1 2 0 2 2 0 3 2 0 4 2 2 5 2 0 6 2 0 7 2 0|0 3 0 1 3 0 2 3 0 3 3 0 4 3 1 5 3 0 6 3 0 7 3 0|0 4 0 1 4 0 2 4 0 3 4 0 4 4 0 5 4 0 6 4 0 7 4 0",
            "3|1 2 2 0 0 0|2 5 2 0 0 30|3 5 3 0 0 30|1")]
        public void Solve_TargetLessCoveredEnemy(string initInput, string stepInput)
        {
            var reader = new ConsoleReader(initInput + "|" + stepInput);
            var init = reader.ReadInit();
            var state = reader.ReadState(init);

            // Assert initialization data
            Assert.That(init.Agents.Count, Is.EqualTo(3), "Should have 3 agents in init data (1 ours, 2 enemies)");

            // Verify cover tiles exist
            var coverTile1 = init.Tiles.FirstOrDefault(t => t.X == 4 && t.Y == 2 && t.TileType == 2);
            var coverTile2 = init.Tiles.FirstOrDefault(t => t.X == 4 && t.Y == 3 && t.TileType == 1);
            Assert.That(coverTile1, Is.Not.Null, "Should have high cover (type 2) at (4,2)");
            Assert.That(coverTile2, Is.Not.Null, "Should have low cover (type 1) at (4,3)");

            // Assert turn state data
            Assert.That(state.AllAgents.Count, Is.EqualTo(3), "Should have 3 total agents");
            Assert.That(state.MyAgents.Count, Is.EqualTo(1), "Should have 1 my agent");

            // Verify my agent position
            var myAgent = state.MyAgents.Find(a => a.AgentId == 1);
            Assert.That(myAgent, Is.Not.Null, "My agent 1 should exist");
            Assert.That(myAgent.X, Is.EqualTo(2), "My agent should be at x=2");
            Assert.That(myAgent.Y, Is.EqualTo(2), "My agent should be at y=2");

            // Verify enemies have same wetness and positions relative to cover
            var enemy2 = state.AllAgents.Find(a => a.AgentId == 2);
            var enemy3 = state.AllAgents.Find(a => a.AgentId == 3);
            Assert.That(enemy2, Is.Not.Null, "Enemy 2 should exist");
            Assert.That(enemy3, Is.Not.Null, "Enemy 3 should exist");
            Assert.That(enemy2.Wetness, Is.EqualTo(30), "Enemy 2 should have 30 wetness");
            Assert.That(enemy3.Wetness, Is.EqualTo(30), "Enemy 3 should have 30 wetness (same as enemy 2)");
            Assert.That(enemy2.X, Is.EqualTo(5), "Enemy 2 should be at x=5");
            Assert.That(enemy2.Y, Is.EqualTo(2), "Enemy 2 should be at y=2 (with high cover at 4,2)");
            Assert.That(enemy3.X, Is.EqualTo(5), "Enemy 3 should be at x=5");
            Assert.That(enemy3.Y, Is.EqualTo(3), "Enemy 3 should be at y=3 (with low cover at 4,3)");

            // Test solver targets less protected enemy
            var solver = new Solver(init);
            var countdown = new Countdown(1000);
            var solutions = solver.GetSolutions(state, countdown).ToList();
            Assert.That(solutions.Count, Is.GreaterThan(0), "Solver should return at least one solution");

            var bestSolution = solutions.Last();
            var commands = bestSolution.Move.ToList();

            Assert.That(commands.Count, Is.EqualTo(1), "Solver should return commands for 1 agent");

            // Verify agent shoots at the enemy with less cover (agent 3 with low cover)
            var shootCommands = commands.Where(c => c.Commands.OfType<Shoot>().Any()).ToList();
            Assert.That(shootCommands.Count, Is.EqualTo(1), "Agent should shoot");

            var shoot = shootCommands[0].Commands.OfType<Shoot>().FirstOrDefault();
            Assert.That(shoot.AgentId, Is.EqualTo(3), 
                "Should shoot at enemy 3 at (5,3) (less protected with low cover) instead of enemy 2 at (5,2) (high cover)");

            Console.WriteLine($"Best solution score: {bestSolution.Score}");
            Console.WriteLine($"My agent at (2,2) shooting from LEFT at targets on the RIGHT:");
            Console.WriteLine($"Enemy 2 at (5,2): behind HIGH cover (type 2) at (4,2) = 75% protection");
            Console.WriteLine($"Enemy 3 at (5,3): behind LOW cover (type 1) at (4,3) = 50% protection");
            Console.WriteLine($"Commands:");
            foreach (var cmd in commands)
            {
                Console.WriteLine($"  {cmd}");
            }
        }

        [TestCase(
            "0|3|1 0 0 6 24 0|2 1 0 6 20 0|3 1 0 6 20 0|8 5|0 0 0 1 0 0 2 0 0 3 0 0 4 0 0 5 0 0 6 0 0 7 0 0|0 1 0 1 1 0 2 1 0 3 1 0 4 1 0 5 1 0 6 1 0 7 1 0|0 2 0 1 2 0 2 2 0 3 2 0 4 2 0 5 2 0 6 2 0 7 2 0|0 3 0 1 3 0 2 3 0 3 3 2 4 3 0 5 3 0 6 3 0 7 3 0|0 4 0 1 4 0 2 4 0 3 4 0 4 4 0 5 4 0 6 4 0 7 4 0",
            "3|1 2 2 0 0 0|2 5 2 0 0 30|3 5 3 0 0 30|1")]
        public void Solve_MoveIntoCover(string initInput, string stepInput)
        {
            var reader = new ConsoleReader(initInput + "|" + stepInput);
            var init = reader.ReadInit();
            var state = reader.ReadState(init);

            // Assert initialization data
            Assert.That(init.Agents.Count, Is.EqualTo(3), "Should have 3 agents in init data (1 ours, 2 enemies)");

            // Verify high cover tile exists at (3,3) - right of target position (2,3)
            var coverTile = init.Tiles.FirstOrDefault(t => t.X == 3 && t.Y == 3 && t.TileType == 2);
            Assert.That(coverTile, Is.Not.Null, "Should have high cover (type 2) at (3,3)");

            // Assert turn state data
            Assert.That(state.AllAgents.Count, Is.EqualTo(3), "Should have 3 total agents");
            Assert.That(state.MyAgents.Count, Is.EqualTo(1), "Should have 1 my agent");

            // Verify my agent starts at (2,2) - not yet protected
            var myAgent = state.MyAgents.Find(a => a.AgentId == 1);
            Assert.That(myAgent, Is.Not.Null, "My agent 1 should exist");
            Assert.That(myAgent.X, Is.EqualTo(2), "My agent should be at x=2");
            Assert.That(myAgent.Y, Is.EqualTo(2), "My agent should be at y=2");

            // Verify enemies at (5,2) and (5,3) with no cover
            var enemy2 = state.AllAgents.Find(a => a.AgentId == 2);
            var enemy3 = state.AllAgents.Find(a => a.AgentId == 3);
            Assert.That(enemy2.X, Is.EqualTo(5), "Enemy 2 should be at x=5");
            Assert.That(enemy2.Y, Is.EqualTo(2), "Enemy 2 should be at y=2 (no cover)");
            Assert.That(enemy3.X, Is.EqualTo(5), "Enemy 3 should be at x=5");
            Assert.That(enemy3.Y, Is.EqualTo(3), "Enemy 3 should be at y=3 (no cover)");

            // Test solver moves agent to (2,3) to get behind high cover at (3,3)
            // From (2,3): cover at (3,3) is between agent (x=2) and enemies (x=5) → 75% damage reduction
            // From (2,2): no adjacent cover → full damage from both enemies
            var solver = new Solver(init);
            var countdown = new Countdown(1000);
            var solutions = solver.GetSolutions(state, countdown).ToList();
            Assert.That(solutions.Count, Is.GreaterThan(0), "Solver should return at least one solution");

            var bestSolution = solutions.Last();
            var commands = bestSolution.Move.ToList();

            Assert.That(commands.Count, Is.EqualTo(1), "Solver should return commands for 1 agent");

            var moveCmd = commands[0].Commands.OfType<Move>().FirstOrDefault();
            Assert.That(moveCmd, Is.Not.Null, "Agent should move to get behind cover");
            Assert.That(moveCmd.Destination.X, Is.EqualTo(2), "Agent should move to x=2");
            Assert.That(moveCmd.Destination.Y, Is.EqualTo(3), "Agent should move to y=3 (adjacent to high cover at 3,3)");

            Console.WriteLine($"Best solution score: {bestSolution.Score}");
            Console.WriteLine($"My agent (2,2) → (2,3): now protected by HIGH cover (type 2) at (3,3)");
            Console.WriteLine($"Enemies at (5,2) and (5,3): damage reduced by 75% from cover");
            Console.WriteLine($"Commands:");
            foreach (var cmd in commands)
            {
                Console.WriteLine($"  {cmd}");
            }
        }

        [TestCase(
            "0|6|1 0 0 6 50 0|2 0 0 6 50 0|3 1 0 6 100 0|4 1 0 6 100 0|5 1 0 6 100 0|6 1 0 6 100 0|13 5|0 0 0 1 0 0 2 0 0 3 0 0 4 0 1 5 0 0 6 0 0 7 0 0 8 0 2 9 0 0 10 0 0 11 0 0 12 0 0|0 1 0 1 1 1 2 1 0 3 1 1 4 1 0 5 1 0 6 1 0 7 1 0 8 1 0 9 1 1 10 1 0 11 1 2 12 1 0|0 2 0 1 2 0 2 2 0 3 2 0 4 2 1 5 2 0 6 2 0 7 2 0 8 2 2 9 2 0 10 2 0 11 2 0 12 2 0|0 3 0 1 3 2 2 3 0 3 3 2 4 3 0 5 3 0 6 3 0 7 3 0 8 3 0 9 3 2 10 3 0 11 3 1 12 3 0|0 4 0 1 4 0 2 4 0 3 4 0 4 4 0 5 4 0 6 4 0 7 4 0 8 4 0 9 4 0 10 4 0 11 4 0 12 4 0",
            "6|1 0 2 0 0 0|2 12 2 0 0 0|3 4 1 0 0 0|4 4 3 0 0 0|5 8 1 0 0 0|6 8 3 0 0 0|2")]
        public void Solve_TwoAgentsTacticalPositioning(string initInput, string stepInput)
        {
            var reader = new ConsoleReader(initInput + "|" + stepInput);
            var init = reader.ReadInit();
            var state = reader.ReadState(init);

            // Assert initialization data: 6 agents (2 ours, 4 enemies)
            Assert.That(init.Agents.Count, Is.EqualTo(6), "Should have 6 agents in init data");
            Assert.That(init.GridWidth, Is.EqualTo(13), "Grid width should be 13");
            Assert.That(init.GridHeight, Is.EqualTo(5), "Grid height should be 5");

            // Assert turn state
            Assert.That(state.AllAgents.Count, Is.EqualTo(6), "Should have 6 total agents");
            Assert.That(state.MyAgents.Count, Is.EqualTo(2), "Should have 2 my agents");

            // Verify my agents positions
            var agent1 = state.MyAgents.Find(a => a.AgentId == 1);
            var agent2 = state.MyAgents.Find(a => a.AgentId == 2);
            Assert.That(agent1.X, Is.EqualTo(0), "Agent 1 should be at x=0");
            Assert.That(agent1.Y, Is.EqualTo(2), "Agent 1 should be at y=2");
            Assert.That(agent2.X, Is.EqualTo(12), "Agent 2 should be at x=12");
            Assert.That(agent2.Y, Is.EqualTo(2), "Agent 2 should be at y=2");

            // Verify enemy positions: two groups at x=4 and x=8
            var enemy3 = state.AllAgents.Find(a => a.AgentId == 3);
            var enemy4 = state.AllAgents.Find(a => a.AgentId == 4);
            var enemy5 = state.AllAgents.Find(a => a.AgentId == 5);
            var enemy6 = state.AllAgents.Find(a => a.AgentId == 6);
            Assert.That(enemy3.X, Is.EqualTo(4), "Enemy 3 at x=4");
            Assert.That(enemy3.Y, Is.EqualTo(1), "Enemy 3 at y=1");
            Assert.That(enemy4.X, Is.EqualTo(4), "Enemy 4 at x=4");
            Assert.That(enemy4.Y, Is.EqualTo(3), "Enemy 4 at y=3");
            Assert.That(enemy5.X, Is.EqualTo(8), "Enemy 5 at x=8");
            Assert.That(enemy5.Y, Is.EqualTo(1), "Enemy 5 at y=1");
            Assert.That(enemy6.X, Is.EqualTo(8), "Enemy 6 at x=8");
            Assert.That(enemy6.Y, Is.EqualTo(3), "Enemy 6 at y=3");

            // Test solver: each agent should target the nearest enemy on their side
            var solver = new Solver(init);
            var countdown = new Countdown(1000);
            var solutions = solver.GetSolutions(state, countdown).ToList();
            Assert.That(solutions.Count, Is.GreaterThan(0), "Solver should return at least one solution");

            var bestSolution = solutions.Last();
            var commands = bestSolution.Move.ToList();
            Assert.That(commands.Count, Is.EqualTo(2), "Solver should return commands for 2 agents");

            // Agent 1: should MOVE to (0,3) and SHOOT enemy 3
            var cmd1 = commands.First(c => c.AgentId == 1);
            var move1 = cmd1.Commands.OfType<Move>().FirstOrDefault();
            var shoot1 = cmd1.Commands.OfType<Shoot>().FirstOrDefault();
            Assert.That(move1, Is.Not.Null, "Agent 1 should move");
            Assert.That(move1.Destination.X, Is.EqualTo(0), "Agent 1 should move to x=0");
            Assert.That(move1.Destination.Y, Is.EqualTo(3), "Agent 1 should move to y=3 (near cover at 1,3)");
            Assert.That(shoot1, Is.Not.Null, "Agent 1 should shoot");
            Assert.That(shoot1.AgentId, Is.EqualTo(3), "Agent 1 should shoot enemy 3 at (4,1)");

            // Agent 2: should MOVE to (12,1) and SHOOT enemy 5
            var cmd2 = commands.First(c => c.AgentId == 2);
            var move2 = cmd2.Commands.OfType<Move>().FirstOrDefault();
            var shoot2 = cmd2.Commands.OfType<Shoot>().FirstOrDefault();
            Assert.That(move2, Is.Not.Null, "Agent 2 should move");
            Assert.That(move2.Destination.X, Is.EqualTo(12), "Agent 2 should move to x=12");
            Assert.That(move2.Destination.Y, Is.EqualTo(1), "Agent 2 should move to y=1 (near cover at 11,1)");
            Assert.That(shoot2, Is.Not.Null, "Agent 2 should shoot");
            Assert.That(shoot2.AgentId, Is.EqualTo(5), "Agent 2 should shoot enemy 5 at (8,1)");

            Console.WriteLine($"Best solution score: {bestSolution.Score}");
            Console.WriteLine($"Total solutions evaluated: {solutions.Count}");
            Console.WriteLine($"Expected: 1;MOVE 0 3;SHOOT 3 / 2;MOVE 12 1;SHOOT 5");
            Console.WriteLine($"Commands:");
            foreach (var cmd in commands)
            {
                Console.WriteLine($"  {cmd}");
            }
        }
    }
}