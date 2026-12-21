using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement.MultiSelect;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements.MultiSelect;

public class MultiSelectDropdown : HtmlElement, IMultiSelectDropdown
{
	[FindBy(How.XPath, ".//div[@class='e-kyc-profile-form-select e-kyc-profile-form-select--income']")]
	private HtmlButton SelectOneOrMoreElement { get; set; }

	[FindBy(How.XPath, ".//div[contains(@class, 'checkboxes-option-list')]")]
	private HtmlElement Dropdown { get; set; }

	[FindBy(How.XPath, ".//div[contains(@class, 'button-wrap')]/button")]
	private HtmlButton DoneHtmlButton { get; set; }

	private IEnumerable<MultiSelectItem> Items =>
		FindAll<MultiSelectItem>(new Locator(How.XPath, ".//div[contains(@class, 'multiselect')]"))
			.ToArray();

	public void CloseDropdown()
	{
		if (IsDropdownOpened())
		{
			DoneHtmlButton.Click();
		}
	}

	public string[] GetAll() =>
		Items.Select(i => i.GetName()).ToArray();

	public string[] GetSelected()
	{
		var items = Items.Where(x => x.IsSelected()).ToArray();
		var values = items.Select(x => x.GetName()).ToArray();
		return values;
	}

	public void OpenDropdown()
	{
		if (!IsDropdownOpened())
		{
			SelectOneOrMoreElement.Click();
		}
	}

	public void SelectItems(params string[] values)
	{
		OpenDropdown();
		Select(values);
		CloseDropdown();
	}

	private bool IsDropdownOpened() => !Dropdown.HasClass("hidden");

	private void Select(params string[] values)
	{
		foreach (var item in values)
		{
			Items.First(x => x.GetName().Equals(item)).Check();
		}
	}
}
