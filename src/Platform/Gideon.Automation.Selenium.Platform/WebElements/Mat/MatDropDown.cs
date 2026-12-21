using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement.Mat;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.Mat;

public class MatDropDown : HtmlElement, IMatDropDown
{
	[FindBy(How.XPath, ".//mat-select[@id='mat-select-0']")]
	private MatSelect MatSelect { get; set; }

	public void SetValue(string value)
	{
		MatSelect.Open();
		MatSelect.Select(value);
	}

	public string[] GetOptions() =>
		MatSelect.GetOptions();
}
