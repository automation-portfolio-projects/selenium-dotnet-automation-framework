namespace Gideon.Automation.Selenium.Model.Platform.Element;

public class UrlAttribute(string url) : Attribute
{
	public string Url { get; private set; } = url;
}
