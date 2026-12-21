namespace Gideon.Automation.Selenium.Model.Platform.WebElement.MultiSelect;

public interface IMultiSelectDropdown
{
	void SelectItems(params string[] values);
	string[] GetSelected();
	void OpenDropdown();
	void CloseDropdown();
	string[] GetAll();
}
