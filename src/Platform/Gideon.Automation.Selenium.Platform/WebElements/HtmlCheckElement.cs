using Gideon.Automation.Selenium.Model.Platform.WebElement;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class HtmlCheckElement : HtmlElement, IHtmlCheckbox
{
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

	public bool IsChecked() => HasClass("checked");
}
