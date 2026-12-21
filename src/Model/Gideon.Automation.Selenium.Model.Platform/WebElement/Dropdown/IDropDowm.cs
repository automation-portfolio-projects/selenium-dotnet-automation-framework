namespace Gideon.Automation.Selenium.Model.Platform.WebElement.Dropdown;

public interface IDropDowm
{
	string[] GetOptions();
	void Choose(string option);
}
