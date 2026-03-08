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
            Assert.That(bestSolution.Score, Is.LessThanOrEqualTo(0), "Best solution should have negative or zero score");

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
                Assert.That(agentCommand.Command, Is.TypeOf<Move>().Or.TypeOf<Wait>(), "Command should be Move or Wait");

                var outputLine = $"{agentCommand.AgentId};{agentCommand.Command}";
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
            "0|4|1 0 0 6 24 0|2 0 0 6 24 0|3 1 0 6 20 0|4 1 0 6 20 0|8 5|0 0 0 1 0 0 2 0 0 3 0 0 4 0 0 5 0 0 6 0 0 7 0 0|0 1 0 1 1 0 2 1 0 3 1 0 4 1 0 5 1 0 6 1 0 7 1 0|0 2 0 1 2 0 2 2 0 3 2 0 4 2 0 5 2 0 6 2 0 7 2 0|0 3 0 1 3 0 2 3 0 3 3 0 4 3 0 5 3 0 6 3 0 7 3 0|0 4 0 1 4 0 2 4 0 3 4 0 4 4 0 5 4 0 6 4 0 7 4 0",
            "4|1 0 0 0 0 0|2 0 4 0 0 0|3 2 0 0 0 45|4 2 4 0 0 75|2")]
        public void Solve_TargetWettestEnemy(string initInput, string stepInput)
        {
            var reader = new ConsoleReader(initInput + "|" + stepInput);
            var init = reader.ReadInit();
            var state = reader.ReadState(init);

            // Assert initialization data
            Assert.That(init.Agents.Count, Is.EqualTo(4), "Should have 4 agents in init data (2 ours, 2 enemies)");

            // Assert turn state data with enemies having different wetness
            Assert.That(state.AllAgents.Count, Is.EqualTo(4), "Should have 4 total agents");
            Assert.That(state.MyAgents.Count, Is.EqualTo(2), "Should have 2 my agents");

            // Verify enemy wetness levels
            var enemy3 = state.AllAgents.Find(a => a.AgentId == 3);
            var enemy4 = state.AllAgents.Find(a => a.AgentId == 4);
            Assert.That(enemy3, Is.Not.Null, "Enemy 3 should exist");
            Assert.That(enemy4, Is.Not.Null, "Enemy 4 should exist");
            Assert.That(enemy3.Wetness, Is.EqualTo(45), "Enemy 3 should have 45 wetness");
            Assert.That(enemy4.Wetness, Is.EqualTo(75), "Enemy 4 should have 75 wetness (wettest)");

            // Test solver targets the wettest enemy
            var solver = new Solver(init);
            var countdown = new Countdown(1000);
            var solutions = solver.GetSolutions(state, countdown).ToList();
            Assert.That(solutions.Count, Is.GreaterThan(0), "Solver should return at least one solution");

            var bestSolution = solutions.Last();
            var commands = bestSolution.Move.ToList();

            Assert.That(commands.Count, Is.EqualTo(2), "Solver should return commands for 2 agents");

            // Verify both agents shoot at the wettest enemy (agent 4 with 75 wetness)
            var shootCommands = commands.Where(c => c.Command is Shoot).ToList();
            Assert.That(shootCommands.Count, Is.EqualTo(2), "Both agents should shoot");

            foreach (var shootCommand in shootCommands)
            {
                var shoot = shootCommand.Command as Shoot;
                Assert.That(shoot.AgentId, Is.EqualTo(4), "Should shoot at the wettest enemy (agent 4 with 75 wetness)");
            }

            Console.WriteLine($"Best solution score: {bestSolution.Score}");
            Console.WriteLine($"Wettest enemy: Agent 4 with {enemy4.Wetness} wetness");
            Console.WriteLine($"Commands:");
            foreach (var cmd in commands)
            {
                Console.WriteLine($"  Agent {cmd.AgentId}: {cmd.Command}");
            }
        }
    }
}