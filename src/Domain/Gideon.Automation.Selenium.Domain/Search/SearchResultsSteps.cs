using Gideon.Automation.Selenium.Model.Domain.Search;
using Gideon.Automation.Selenium.Platform.Factory;

namespace Gideon.Automation.Selenium.Domain.Search;

public class SearchResultsSteps(Model.Platform.WebDriver.Driver.IWebDriver webDriver) : ISearchResultsSteps
{
	private SearchPage SearchPage => PageFactory.Get<SearchPage>(webDriver);

	public string[] GetResults() =>
		SearchPage.ResultsElements.Select(h => h.GetText()).ToArray();

	public bool IsCaptchaOpened() => webDriver.GetUrl().Contains("/sorry/");
}
