using Gideon.Automation.Selenium.Model.Platform.Element;

namespace Gideon.Automation.Selenium.Model.Platform.WebElement;

public interface IHtmlTextElement : IHtmlElement
{
	void SetText(string text);
	string GetValue();
	string GetPlaceholder();
}
