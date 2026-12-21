# GIDEON-SYSTEM | Selenium .NET test automation framework

A browser testing portfolio project built with **Selenium WebDriver, .NET 10, C# 14, Reqnroll and xUnit**. It demonstrates how a team can describe a search flow in plain language, run independent checks in parallel and review test results on a pull request.

The example covers two outcomes on a [local search page](tests/Gideon.Automation.xUnit.Tests/Fixtures/search.html). A matching query returns one result. An unknown query returns none. Both tests use real Chrome sessions and the same page object, so a selector change has one place to go.

[Architecture and engineering principles](docs/architecture.md) · [GitHub Actions](.github/workflows/pr-validation.yml) · [Solution](Gideon.Automation.Selenium.slnx)

## Follow a test from scenario to browser

```gherkin
Scenario: Search for Selenium
    Given the local search page is open
    When I submit "Selenium"
    Then the result is "Selenium WebDriver"
```

1. [MatchingSearch.feature](tests/Gideon.Automation.xUnit.Tests/Features/MatchingSearch.feature) describes the expected behavior.
2. [LocalSearchDefinition](tests/Gideon.Automation.xUnit.Tests/Features/LocalSearch.Definition.cs) binds the steps and asserts the result.
3. [SearchSteps](src/Domain/Gideon.Automation.Selenium.Domain/Search/SearchSteps.cs) submits the query through [SearchPage](src/Domain/Gideon.Automation.Selenium.Domain/Search/SearchPage.cs), which owns the locators.
4. [SearchResultsSteps](src/Domain/Gideon.Automation.Selenium.Domain/Search/SearchResultsSteps.cs) reads the headings for the assertion.

The framework follows **SOLID, KISS, DRY and YAGNI** as design guidelines. The [technical walkthrough](docs/architecture.md) shows how these principles inform the Page Object Model, factories, driver adapter and dependency injection.

## Run the demo

Install the .NET 10 SDK, Google Chrome and PowerShell 7. The first run may require network access to restore NuGet packages and resolve ChromeDriver through Selenium Manager. Run these commands from the repository root.

```powershell
dotnet restore
dotnet build -c Release --no-restore
./scripts/ci/Run-Tests.ps1 -Category All
```

Expect **two passing local scenarios** and a report at `artifacts/test-results/e2e.trx`. The script runs headless. To watch both browsers, run the following command after building.

```powershell
dotnet test -c Release --no-build --filter "Category!=External" --environment testrun.chrome.headless=false
```

### Choose the scope

| CI category | Coverage |
| --- | --- |
| `Smoke` | Matching query returns the expected heading |
| `Regression` | Unknown query returns no headings |
| `E2E` | Both local browser scenarios |
| `All` | Every scenario without the `@External` tag |

Two additional Google examples assert that Google presents a CAPTCHA. That behavior depends on the network and browser session, so these examples stay outside the required checks. To include them, run `dotnet test -c Release --no-build --environment testrun.chrome.headless=true`.

## Parallel execution

Reqnroll generates an xUnit class for each feature. Independent features can run concurrently. Scenarios within one feature run sequentially. Each scenario has its own driver and log files.

The [xUnit runner settings](tests/Gideon.Automation.xUnit.Tests/xunit.runner.json) allow up to 10 threads. Set `maxParallelThreads` to `1` and rebuild for a serial run. To verify concurrency, compare the `startTime` and `endTime` values of the test results in the TRX report.

## Continuous integration

[PR validation](.github/workflows/pr-validation.yml) runs on pull requests and pushes to `develop` and `main`. [Manual test execution](.github/workflows/test-execution.yml) lets reviewers choose a category. Both call the [reusable runner](.github/workflows/reusable-test-runner.yml) to build Release, run headless Chrome and upload available TRX reports for 14 days.

Open **Actions > workflow run > Summary** to see totals, status and duration for each test, including failed runs. Download the `test-results-<category>` artifact for the full TRX report.

The [quality gate](scripts/ci/Assert-TestResults.ps1) rejects missing reports, empty runs, skipped tests and failures. Run `./scripts/ci/Test-QualityGate.ps1` to exercise the gate without launching a browser.
