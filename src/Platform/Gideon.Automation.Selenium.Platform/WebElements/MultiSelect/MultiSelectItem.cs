using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement.MultiSelect;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.MultiSelect;

public class MultiSelectItem : HtmlElement, IMultiSelectItem
{
	[FindBy(How.XPath, ".//div[@class='w-kyc-quest-box-fake-cb sprite-ui']")]
	private HtmlCheckbox HtmlCheckbox { get; set; }

	public string GetName() => GetText().Trim();

	public bool IsSelected() => HtmlCheckbox.IsChecked();

	public void Select(string value) => HtmlCheckbox.Check();

	public void SetValue(string name, bool value) => throw new NotImplementedException();

	public void UnCheck()
	{
		if (HtmlCheckbox.IsChecked())
		{
			HtmlCheckbox.Uncheck();
		}
	}

	public void Check()
	{
		if (!HtmlCheckbox.IsChecked())
		{
			HtmlCheckbox.Check();
		}
	}
}
