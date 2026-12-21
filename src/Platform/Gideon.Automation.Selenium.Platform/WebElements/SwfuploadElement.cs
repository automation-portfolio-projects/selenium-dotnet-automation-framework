using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class SwfuploadElement : HtmlElement
{
	[FindBy(How.XPath, "./a")]
	public HtmlLink Link { get; set; }

	[FindBy(How.XPath, ".//input[@type='file']")]
	public HtmlButton Input { get; set; }
}
