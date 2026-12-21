using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement.AutoComplete;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.AutoComplete;

public class HtmlAutocompleteDropdown : HtmlElement, IHtmlAutocompleteDropdown
{
	private HtmlLink[] Items =>
		FindAll<HtmlLink>(new Locator(How.XPath, ".//div[@id='autocomplete-results']")).ToArray();

	public HtmlLink[] GetItems() => Items;

	public string[] GetValues() => Items.Select(x => x.GetText()).ToArray();

	public void Select(string value) => Items.First(i => i.GetText().Equals(value)).Click();
}
