namespace Gideon.Automation.Selenium.Model.Platform.WebElement;

public interface ISelectBox
{
	void OpenedDropdown();
	void SetValue(string value);
	string GetSelected();
	string[] GetValues();
}
