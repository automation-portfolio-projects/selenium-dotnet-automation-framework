namespace Gideon.Automation.Selenium.Model.Platform.WebElement;

public interface ISearchDropdown
{
	void Search(string value);
	void SetValue(string value);
	void Select(string value);
	string[] GetValues();
	bool IsDropdownDisplayed();
}
