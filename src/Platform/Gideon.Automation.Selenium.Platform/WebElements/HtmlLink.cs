using Gideon.Automation.Selenium.Model.Platform.WebElement;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class HtmlLink : HtmlElement, IHtmlLink
{
	public string GetLink() => GetAttribute("href");

	public new void Click() => base.Click();
}
