namespace Gideon.Automation.Selenium.Model.Domain.Search;

public interface ISearchResultsSteps
{
	string[] GetResults();
	bool IsCaptchaOpened();
}
