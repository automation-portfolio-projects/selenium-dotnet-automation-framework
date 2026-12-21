using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;
using Gideon.Automation.Selenium.Platform.Page;
using Gideon.Automation.Selenium.Platform.WebElements;

using SeleniumExtras.PageObjects;

namespace Gideon.Automation.Selenium.Domain.Search;

public class SearchPage(Model.Platform.WebDriver.Driver.IWebDriver webDriver) : WebPage(webDriver)
{
	public HtmlTextBox SearchInput
		=> Find<HtmlTextBox>(new Locator(How.CssSelector, "input.lst.Ucigb"));

	public HtmlElement[] ResultsElements =>
		[.. FindAll<HtmlElement>(new Locator(How.CssSelector, "#search h3"))];
}
