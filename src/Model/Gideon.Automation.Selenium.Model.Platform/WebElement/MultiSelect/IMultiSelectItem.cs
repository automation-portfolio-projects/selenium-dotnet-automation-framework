namespace Gideon.Automation.Selenium.Model.Platform.WebElement.MultiSelect;

public interface IMultiSelectItem
{
	bool IsSelected();
	void Check();
	void UnCheck();
	void SetValue(string name, bool value);
	void Select(string value);
	string GetName();
}
