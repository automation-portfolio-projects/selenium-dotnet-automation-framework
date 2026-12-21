using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.Dropdowns;

public class SelectDropdown : HtmlElement
{
	[FindBy(How.XPath, ".//et-deposit-payment-method-dropdown")]
	public MethodDropDown MethodDropDown { get; set; }
}
