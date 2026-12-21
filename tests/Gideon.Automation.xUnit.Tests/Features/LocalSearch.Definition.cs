using Gideon.Automation.Selenium.Model.Domain.Search;
using Driver = Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver.IWebDriver;
using Xunit;

namespace Gideon.Automation.xUnit.Tests.Features;

[Binding]
public class LocalSearchDefinition(Driver driver, ISearchSteps search, ISearchResultsSteps results)
{
    [Given("the local search page is open")]
    public void Open() =>
        driver.Get(new Uri(Path.Combine(AppContext.BaseDirectory, "Fixtures", "search.html")).AbsoluteUri);

    [When("I submit {string}")]
    public void Submit(string query) => search.Search(query);

    [Then("the result is {string}")]
    public void CheckResult(string expected) => Assert.Equal(expected, Assert.Single(results.GetResults()));

    [Then("no results are shown")]
    public void CheckEmpty() => Assert.Empty(results.GetResults());
}
