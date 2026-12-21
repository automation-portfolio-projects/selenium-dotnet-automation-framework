namespace Gideon.Automation.Selenium.Model.Platform.WebDriver.Locator;

public class Locator(How how, string @using)
{
	public How How { get; } = how;

	public string Using { get; } = @using;
}
