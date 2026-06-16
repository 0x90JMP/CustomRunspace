using System;

// Just looping until we exeit. Runspace is created as runner and executes input until we exit. 
// (Said twice but cba to write it better).
namespace PSRunner.Core
{
    internal class InteractiveMode
    {
        private readonly ScriptRunner runner;

        // Runspace creation for our while loop.
        internal InteractiveMode()
        {
            runner = new ScriptRunner();
        }

        internal void Run()
        {
            Console.WriteLine("'exit' to quit.");
            Console.WriteLine();

            // Just keep executing commands in/via the runspace until we exit. 
            while (true)
            {
                Console.Write("PS> ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    string result = runner.Execute(input);
                    if (!string.IsNullOrEmpty(result))
                        Console.WriteLine(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            runner.Dispose();
        }
    }
}
