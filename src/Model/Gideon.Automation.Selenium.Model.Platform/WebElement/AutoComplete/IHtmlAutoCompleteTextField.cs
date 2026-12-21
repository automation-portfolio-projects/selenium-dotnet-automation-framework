namespace Gideon.Automation.Selenium.Model.Platform.WebElement.AutoComplete;

public interface IHtmlAutoCompleteTextField
{
	string GetLabel();
	string GetPlaceHolder();
	string GetValue();
	void SetValue(string value);
	void SetText(string value);
	string[] GetDropdownValues();
}
