using FluentAssertions;

using Gideon.Automation.Selenium.Model.Domain.Search;

namespace Gideon.Automation.xUnit.Tests.Features;

[Binding, Scope(Feature = "Default")]
public class DefaultDefinition(
	ISearchSteps searchSteps,
	ISearchResultsSteps searchResultsSteps) : DefinitionBase
{
	[Given("user has opened {string} search engine")]
	public void GivenUserHasOpenedSearchEngine(
		string searchEngineName) => searchSteps.Open(searchEngineName);

	[When("user search by {string} search word")]
	public void WhenUserSearchBySearchWord(
		string value) => searchSteps.Search(value);

	[Then("user sees that captcha (.*)")]
	public void ThenUserSeesTheInResult(
		bool expectedValue)
	{
		var actualValue = searchResultsSteps.IsCaptchaOpened();
		actualValue
			.Should()
			.Be(expectedValue);
	}
}
