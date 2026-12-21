# Selenium .NET automation framework

All projects inherit .NET 10 and C# 14 from Directory.Build.props.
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

Set the headless flag to `false` to watch the browsers.

## Parallel execution

Reqnroll generates one xUnit class per feature. Scenarios within a feature
run in sequence. Independent features can run concurrently, up to the
10-thread limit in `tests/Gideon.Automation.xUnit.Tests/xunit.runner.json`.
Rebuild after editing the runner configuration. Set `maxParallelThreads`
to 1 for a serial run. Each scenario owns its browser and logs.

## GitHub Actions

Pull requests and pushes to `develop` and `main` run the Release build
and headless local search scenarios. The manual **Manual test execution** workflow
supports All, Smoke, Regression and E2E. All categories exclude `@External`
because Google can change its CAPTCHA behavior. The unfiltered local command
above includes those scenarios.

Run the same checks locally with PowerShell 7 from the repository root.

```powershell
dotnet build -c Release
./scripts/ci/Test-QualityGate.ps1
./scripts/ci/Run-Tests.ps1 -Category All
```

The gate rejects missing results, zero executed tests, failures and skips.
GitHub Actions retains TRX results for 14 days. Inspect the start and end
times in `artifacts/test-results/e2e.trx` to confirm overlapping runs.
