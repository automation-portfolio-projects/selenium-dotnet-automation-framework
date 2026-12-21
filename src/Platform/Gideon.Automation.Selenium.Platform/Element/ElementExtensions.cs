using Gideon.Automation.Selenium.Model.Platform.Element;

using IWebDriver = Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver.IWebDriver;

namespace Gideon.Automation.Selenium.Platform.Element;

public static class ElementExtensions
{
	public static void ScrollDown(this HtmlElement nativeElement, IWebDriver webDriver) =>
		new Actions(((WebDriver)webDriver).GetNativeDriver())
			.SendKeys(((IHtmlElement)nativeElement).GetNativeElement(), Keys.End)
			.Perform();

	public static void ScrollUp(this HtmlElement nativeElement, IWebDriver webDriver) =>
		new Actions(((WebDriver)webDriver).GetNativeDriver())
			.SendKeys(((IHtmlElement)nativeElement).GetNativeElement(), Keys.Up)
			.Perform();
}
