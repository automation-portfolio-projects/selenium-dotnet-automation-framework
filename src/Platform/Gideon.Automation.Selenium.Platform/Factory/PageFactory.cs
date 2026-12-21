using IWebDriver = Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver.IWebDriver;

using Gideon.Automation.Selenium.Model.Platform.Page;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.Factory;

public static class PageFactory
{
	public static TPage Get<TPage>(IWebDriver driver)
		where TPage : IWebPage
	{
		IWebPage page = (TPage)Activator.CreateInstance(typeof(TPage), driver);
		InitPage(page);
		return (TPage)page;
	}

	private static void InitPage(IWebPage page)
	{
		if (page.GetType().HasUrlAttribute())
		{
			page.Address = page.GetType().GetUrlAttribute().Url;
		}

		ElementFactory.InitProperties(page);
	}
}
