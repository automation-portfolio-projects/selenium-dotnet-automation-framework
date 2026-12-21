namespace Gideon.Automation.Selenium.Model.Platform.WebElement.Mat;

public interface IMatSelect
{
	void Open();
	void Select(string option);
	string[] GetOptions();
}
