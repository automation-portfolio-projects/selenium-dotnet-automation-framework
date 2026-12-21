namespace Gideon.Automation.Selenium.Model.Platform.WebElement.AutoComplete;

public interface IHtmlAutocompleteDropdown
{
	void Select(string value);
	string[] GetValues();
}
