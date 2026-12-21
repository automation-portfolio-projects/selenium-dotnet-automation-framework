using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement.Dropdown;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class DropDowm : HtmlElement, IDropDowm
{
	[FindBy(How.XPath, "./a")]
	private HtmlButton OpenButton { get; set; }

	[FindBy(How.XPath, ".//div[@class='drop-select-box']")]
	private HtmlElement DropSelectBox { get; set; }

	private HtmlLink[] Options =>
		DropSelectBox.FindAll<HtmlLink>(new Locator(How.XPath, ".//a"))
			.ToArray();

	public string[] GetOptions() =>
		Options.Select(i => i.GetText().Trim()).ToArray();

	public void Choose(string option)
	{
		Open();
		SetValue(option);
	}

	private void Open()
	{
		OpenButton.Click();
		WaitFor.Condition(
			() => DropSelectBox.GetDisplayed(),
			"The 'DropDown' wasn't opened.",
			TimeSpan.FromSeconds(15));
	}

	private void SetValue(string option) =>
		Options.Single(i => i.GetText().Contains(option))
			.Click();
}
