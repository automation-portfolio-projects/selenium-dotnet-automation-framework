using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.Dropdowns;

public class SelectOption : HtmlElement
{
	[FindBy(How.XPath, ".//span")]
	public HtmlLabel Name { get; set; }
}
