namespace Gideon.Automation.Selenium.Model.Platform.Element;

public interface INative
{
	IWebElement FindElement(Locator.Locator locator, int index);
	IReadOnlyCollection<IWebElement> FindElements(Locator.Locator locator);
}
