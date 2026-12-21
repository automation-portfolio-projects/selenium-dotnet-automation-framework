# Architecture and design decisions

[Back to the demo](../README.md)

The design separates the behavior a reviewer cares about from the mechanics of controlling Chrome. For example, a new expected heading changes the scenario. A new CSS selector changes the page object. Browser startup options belong in the driver.

## How a scenario runs

```mermaid
flowchart TD
    Feature["Gherkin scenario"] --> Binding["Reqnroll binding and xUnit assertions"]
    Binding --> Steps["SearchSteps and SearchResultsSteps"]
    Steps --> Page["SearchPage"]
    Page --> Elements["WebPage and typed HTML elements"]
    Elements --> Driver["Framework WebDriver"]
    Driver --> Chrome["Selenium WebDriver and Chrome"]
    Bootstrap["Bootstrap and Autofac modules"] -. inject .-> Binding
    Bootstrap -. inject .-> Steps
```

| Area | Responsibility |
| --- | --- |
| [Tests](../tests/Gideon.Automation.xUnit.Tests) | Feature files, bindings, assertions, browser cleanup and the local HTML fixture |
| [Bootstrap](../tests/Gideon.Automation.Bootstrap/Bootstraper.cs) | Combines configuration, logging and Autofac modules |
| [Domain](../src/Domain/Gideon.Automation.Selenium.Domain) | Search workflows, result extraction and page-specific locators |
| [Model](../src/Model) | Interfaces for domain operations, elements, configuration and the driver |
| [Platform](../src/Platform) | Browser lifecycle, reusable controls, waits, factories and settings |

The solution centralizes compiler settings in [Directory.Build.props](../Directory.Build.props) and dependency versions in [Directory.Packages.props](../Directory.Packages.props).

## Patterns in the code

| Pattern | Implementation and trade-off |
| --- | --- |
| Page Object Model | [SearchPage](../src/Domain/Gideon.Automation.Selenium.Domain/Search/SearchPage.cs) exposes the input and result headings. Step bindings use domain operations and never need CSS selectors. |
| Simple factories | [PageFactory](../src/Platform/Gideon.Automation.Selenium.Platform/Factory/PageFactory.cs) constructs pages. [ElementFactory](../src/Platform/Gideon.Automation.Selenium.Platform/Factory/ElementFactory.cs) creates typed elements and initializes attributed properties. Reflection moves some construction errors to runtime. |
| Adapter | The [driver wrapper](../src/Platform/Gideon.Automation.Selenium.Platform/Driver/WebDriver.cs) translates the framework’s [IWebDriver](../src/Model/Gideon.Automation.Selenium.Model.Platform.WebDriver/Driver/IWebDriver.cs) operations into Selenium calls. [WebPage](../src/Platform/Gideon.Automation.Selenium.Platform/Page/WebPage.cs) still accesses the concrete wrapper for native operations, so replacing Selenium would require platform changes. |
| Constructor injection and composition root | [TestDependencies](../tests/Gideon.Automation.xUnit.Tests/Hooks/TestDependencies.cs) creates the scenario container. [DomainModule](../src/Domain/Gideon.Automation.Selenium.Domain/Autofac/DomainModule.cs) and [SeleniumPlatformModule](../src/Platform/Gideon.Automation.Selenium.Platform/Autofac/SeleniumPlatformModule.cs) register the implementations. A single driver instance belongs to that container. |
| Iterator | [HtmlElementsCollection](../src/Platform/Gideon.Automation.Selenium.Platform/Element/HtmlElementsCollection.cs) yields a typed wrapper for each matched native element, letting result steps use ordinary C# enumeration. |

## Engineering principles

These are guidelines for extending the framework. The search example illustrates where each applies.

| Principle | Practical application |
| --- | --- |
| **S**ingle responsibility | Keep selectors in the page, actions in domain steps and expected outcomes in the test. |
| **O**pen/closed | Add a page by deriving from `WebPage` and composing existing controls. A page-specific selector requires no change to the shared factory. |
| **L**iskov substitution | A specialized control such as [HtmlTextBox](../src/Platform/Gideon.Automation.Selenium.Platform/WebElements/HtmlTextBox.cs) must preserve the inherited visibility and element lookup behavior expected by callers of `HtmlElement`. |
| **I**nterface segregation | [ISearchSteps](../src/Model/Gideon.Automation.Selenium.Model.Domain/Search/ISearchSteps.cs) handles opening and submitting searches. [ISearchResultsSteps](../src/Model/Gideon.Automation.Selenium.Model.Domain/Search/ISearchResultsSteps.cs) handles reading results. |
| **D**ependency inversion | Bindings request domain interfaces. Autofac selects the concrete implementations at startup. |
| **KISS** | A single HTML file exercises real browser interactions without a web server or database. |
| **DRY** | Both local scenarios reuse one set of bindings and page locators. Both workflow entry points share one test runner. |
| **YAGNI** | The demo covers the two outcomes it needs with a small fixture. Add infrastructure such as a hosted search service only when a test requires it. |

## Adding a scenario

1. Describe the behavior in the [features directory](../tests/Gideon.Automation.xUnit.Tests/Features). Keep related examples together. Use a separate feature for an independent flow that can run concurrently.
2. Reuse existing bindings where the wording and behavior match. Put new locators on the appropriate page and new business actions in the domain layer.
3. Register new services in the relevant Autofac module. Keep mutable browser state local to the scenario. [CommonHooks](../tests/Gideon.Automation.xUnit.Tests/Hooks/Hooks.cs) closes the driver after each scenario.
4. Tag the scenario for the appropriate suite. Use `@External` for examples that depend on third-party behavior. Run the relevant category and inspect the TRX report.
