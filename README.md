# Selenium .NET automation framework

All 11 projects inherit .NET 10 and C# 14 from Directory.Build.props.
Package versions are managed in Directory.Packages.props.

## Run locally

Install the .NET 10 SDK and Google Chrome. Selenium Manager resolves
ChromeDriver on the first run, which may require network access.

From the solution directory in PowerShell run

```powershell
dotnet restore
dotnet build --no-restore
[Environment]::SetEnvironmentVariable('testrun.chrome.headless', 'true')
dotnet test --no-build
```

Set the headless flag to `false` to watch the browser. The xUnit tests
open the bundled task board and check task completion and validation.
They use the default local configuration in `default.runsettings.json`.
