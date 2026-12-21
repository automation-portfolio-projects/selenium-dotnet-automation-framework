namespace Gideon.Automation.Selenium.Model.Platform.WebElement.Dropdown;

public interface IMethodDropdown
{
	void OpenDropdown();
	void Select(string option);
	string[] GetOptions();
}
