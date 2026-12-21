using IWebDriver = OpenQA.Selenium.IWebDriver;

namespace Gideon.Automation.Selenium.Platform.Driver;

internal static class WebDriverExtensions
{
	public static bool Alive(this IWebDriver driver)
	{
		try
		{
			// Poke web driver.
			var handle = driver.CurrentWindowHandle;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
