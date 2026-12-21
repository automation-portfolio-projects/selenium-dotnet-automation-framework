namespace Gideon.Automation.Selenium.Model.Platform.WebDriver.Locator;

public class FindByAttribute(How how, string @using) : Attribute
{
	public How How { get; } = how;

	public string Using { get; } = @using;
}
