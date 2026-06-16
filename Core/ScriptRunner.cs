using System;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Management.Automation.Runspaces;

// Creates runspace and executes the stuff we send over ¯\_(ツ)_/¯
namespace PSRunner.Core
{
    internal class ScriptRunner : IDisposable
    {
        private Runspace runspace;

        internal ScriptRunner()
        {
            InitialSessionState iss = InitialSessionState.CreateDefault();
            iss.LanguageMode = PSLanguageMode.FullLanguage;
            runspace = RunspaceFactory.CreateRunspace(iss);
            runspace.Open();
        }

        internal string Execute(string command)
        {
            if (string.IsNullOrEmpty(command))
                return string.Empty;

            try
            {
                using (PowerShell ps = PowerShell.Create())
                {
                    ps.Runspace = runspace;
                    ps.AddScript(command);
                    
                    Collection<PSObject> results = ps.Invoke();
                    
                    string output = string.Empty;
                    foreach (PSObject obj in results)
                    {
                        if (obj != null)
                        {
                            output += obj.ToString() + Environment.NewLine;
                        }
                    }
                    
                    if (ps.HadErrors)
                    {
                        foreach (ErrorRecord err in ps.Streams.Error)
                        {
                            output += err.ToString() + Environment.NewLine;
                        }
                    }
                    
                    return output;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public void Dispose()
        {
            if (runspace != null)
            {
                runspace.Close();
                runspace.Dispose();
            }
        }
    }
}
