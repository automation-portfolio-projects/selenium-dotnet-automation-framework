using Gideon.Automation.Selenium.Model.Domain.Search;

namespace Gideon.Automation.Selenium.Domain.Search;

public class SearchContext(ISearchSteps steps) : ISearchContext
{
	public void SearchAsync(string value) => steps.Search(value);
}
