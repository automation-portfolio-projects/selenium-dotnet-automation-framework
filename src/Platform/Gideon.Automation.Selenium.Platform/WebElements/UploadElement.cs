using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class UploadElement : HtmlElement
{
	[FindBy(How.XPath, ".//div[contains(@class, 'card-title-text')]")]
	public HtmlLabel Title { get; set; }

	[FindBy(How.XPath, ".//span[contains(@class, 'swfupload')]")]
	public SwfuploadElement SwfuploadElement { get; set; }
}
