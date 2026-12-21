namespace Gideon.Automation.Selenium.Model.Platform.Locator;

public static class LocatorConverter
{
	public static By ToSeleniumLocator(this Locator locator) => locator.How switch
	{
		How.Id => By.Id(locator.Using),
		How.CssSelector => By.CssSelector(locator.Using),
		How.TagName => By.TagName(locator.Using),
		How.XPath => By.XPath(locator.Using),
		How.ClassName => By.ClassName(locator.Using),
		How.LinkText => By.LinkText(locator.Using),
		How.Name => By.Name(locator.Using),
		How.PartialLinkText => By.PartialLinkText(locator.Using),
		_ => throw new ArgumentOutOfRangeException()
	};

	public static Locator ToLocator(this FindByAttribute attribute) =>
		new(attribute.How, attribute.Using);
}
