using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.Dropdowns;

public class SelectBody : HtmlElement
{
	public SelectOption[] SelectOptions =>
		FindAll<SelectOption>(new Locator(How.XPath, ".//et-select-body-option"))
			.ToArray();
}
