using System;
using PSRunner.Core;

namespace PSRunner
{
    class Program
    {   
        // Find what commands or files are going to be executed, call ScriptRunner or InteractiveMode
        // and do just that.
        static void Main(string[] args)
        {
            try
            { 
                // Command line switch checks. See what's being passed for execution. 
                if (args.Length == 0)
                {
                    ShowHelp();
                    Environment.Exit(0);
                    return;
                }
                // Check for interactive mode switch and call interactive mode and loop runspace creatioin.
                if (args.Length == 1 && (args[0] == "-i" || args[0] == "--interactive"))
                {
                    var shell = new InteractiveMode();
                    shell.Run();
                    Environment.Exit(0);
                    return;
                }
                // Call ParseCommand to get the command or file to be executed.
                string command = ParseCommand(args);
                if (string.IsNullOrEmpty(command))
                {
                    Environment.Exit(1);
                    return;
                }

                // Execute the returned command or file in custom runspace with FullLanguage mode.
                using (var host = new ScriptRunner())
                {
                    string result = host.Execute(command);
                    if (!string.IsNullOrEmpty(result))
                        Console.WriteLine(result);
                }

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine("PSRunner");
            Console.WriteLine("(No ETW/AMSI evasion)");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  PSRunner.exe -c <command>    Execute PowerShell command");
            Console.WriteLine("  PSRunner.exe -f <file>       Execute PowerShell script file");
            Console.WriteLine("  PSRunner.exe -i              Interactive PowerShell REPL");
            Console.WriteLine("  PSRunner.exe -h              Show this help");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  PSRunner.exe -c \"whoami /all\"");
            Console.WriteLine("  PSRunner.exe -f script.ps1");
            Console.WriteLine("  PSRunner.exe -i");
        }
        // Parse the command line arguments and return the command or file to be executed.
        // Added -- switches to make more work just because auto completion forced me to add :)
        private static string ParseCommand(string[] args)
        {
            if (args.Length < 1)
                return null;

            string flag = args[0].ToLower();

            if (flag == "-h" || flag == "--help")
            {
                ShowHelp();
                return null;
            }

            if (flag == "-c" || flag == "--command")
            {
                if (args.Length < 2)
                    return null;
                return args[1];
            }

            if (flag == "-f" || flag == "--file")
            {
                if (args.Length < 2)
                    return null;
                
                try
                {
                    if (System.IO.File.Exists(args[1]))
                        return System.IO.File.ReadAllText(args[1]);
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }
    }
}
