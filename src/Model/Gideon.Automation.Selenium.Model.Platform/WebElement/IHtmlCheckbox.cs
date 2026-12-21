namespace Gideon.Automation.Selenium.Model.Platform.WebElement;

public interface IHtmlCheckbox
{
	void Check();
	void Uncheck();
	void SetValue(bool value);
	bool IsChecked();
}
