using Gideon.Automation.Extensions.Waiters;
using Gideon.Automation.Selenium.Model.Domain.Search;
using Gideon.Automation.Selenium.Platform.Factory;

namespace Gideon.Automation.Selenium.Domain.Search;

public class SearchSteps(
	Model.Platform.WebDriver.Driver.IWebDriver webDriver) : ISearchSteps
{
	private SearchPage SearchPage => PageFactory.Get<SearchPage>(webDriver);

	public void Open(string value) => webDriver.Get($"https://www.{value}.com");

	public void Search(string value)
	{
		WaitFor.Condition(() => SearchPage.SearchInput.GetDisplayed(), "", TimeSpan.FromMinutes(1));

		SearchPage.SearchInput.SetText(value);

		WaitFor.Condition(() => !SearchPage.SearchInput.GetDisplayed(), "", TimeSpan.FromMinutes(1));
	}
}
