namespace Gideon.Automation.Selenium.Model.Platform.WebElement;

public interface IHtmlCombobox
{
	void Select(string value);
	string[] GetValues();
	string GetSelected();
}
