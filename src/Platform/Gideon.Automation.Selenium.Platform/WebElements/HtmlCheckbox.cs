using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class HtmlCheckbox : HtmlElement, IHtmlCheckbox
{
	[FindBy(How.XPath, ".//input[@type='checkbox']")]
	private HtmlElement Input { get; set; }

	public void Check()
	{
		if (!IsChecked())
		{
			Click();
		}
	}

	public void Uncheck()
	{
		if (IsChecked())
		{
			Click();
		}
	}

	public void SetValue(bool value)
	{
		if (IsChecked() != value)
		{
			Click();
		}
	}

	public bool IsChecked()
	{
		if (!Input.Exists)
		{
			return HasClass("checked");
		}

		return Input.GetAttribute("checked") != null;
	}

	private new void Click()
	{
		if (Input.Exists)
		{
			Input.Click();
		}
		else
		{
			base.Click();
		}
	}
}
