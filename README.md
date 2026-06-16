# PSRunner_CLM - CLM Tool

Creates a custom runspace in FullLanguage mode. It creates the environment to execute from, without PowerShell as the host application.

No evasion techniques, just for enumeration and CLM bypassing.

## What's the point of it?

Simple `AppLocker/CLM` bypass

## Build - ALready Built

```cmd
dotnet build PSRunner_Baseline.csproj -c Release /p:Platform=x64 /v:minimal
```

**Output:** `bin\Release\net48\PSRunner.exe`

## Usage

### Basic Commands

```cmd
# Execute command
PSRunner.exe -c "whoami /all"

# Execute script file
PSRunner.exe -f script.ps1

# Interactive mode
PSRunner.exe -i

# Help
PSRunner.exe -h

Usage:
  PSRunner.exe -c <command>    Execute PowerShell command
  PSRunner.exe -f <file>       Execute PowerShell script file
  PSRunner.exe -i              Interactive PowerShell REPL
  PSRunner.exe -h              Show this help

Examples:
  PSRunner.exe -c "whoami /all"
  PSRunner.exe -f script.ps1
  PSRunner.exe -i
```

### Examples

```cmd
# Test FullLanguage mode (should work)
PSRunner.exe -c '$ExecutionContext.SessionState.LanguageMode'

# Run enumeration
PSRunner.exe -c "Get-Process | Select-Object -First 5"

# Files
PSRunner.exe -f C:\scripts\PowerView.ps1

# Interactive
PSRunner.exe -i

PS> $ExecutionContext.SessionState.LanguageMode

PS> Get-Service | Where-Object {$_.Status -eq 'Running'}
```

