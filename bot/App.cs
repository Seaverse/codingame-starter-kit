namespace bot;

public static class App
{
    [SuppressMessage("ReSharper", "FunctionNeverReturns")]
    private static void Main(string[] args)
    {
        var reader = new ConsoleReader();
        var init = reader.ReadInit();
        reader.FlushToStdErr();
        var solver = new Solver(init);
        var first = true;
        while (true)
        {
            var state = reader.ReadState(init);
            var timer = new Countdown(first ? 1000 : 50); //TODO fix timeouts
            reader.FlushToStdErr();
            var solutions = solver.GetSolutions(state, timer);
            var bestSolution = solutions.Last();
            foreach (var agentCommand in bestSolution.Move)
            {
                Console.WriteLine($"{agentCommand.AgentId};{agentCommand.Command}");
            }
            Console.Error.WriteLine(timer);
            first = false;
        }
    }
}