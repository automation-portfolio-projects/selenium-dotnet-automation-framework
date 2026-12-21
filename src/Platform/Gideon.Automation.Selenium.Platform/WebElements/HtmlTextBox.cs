using Gideon.Automation.Selenium.Model.Platform.WebElement;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class HtmlTextBox : HtmlElement, IHtmlTextElement
{
	public void SetText(string text)
	{
		GetNativeElement().Clear();
		GetNativeElement().SendKeys(text);
		GetNativeElement().SendKeys(Keys.Enter);
	}

	public string GetValue() => GetNativeElement().GetAttribute("value");

	public string GetPlaceholder() => GetNativeElement().GetAttribute("placeholder");
}
