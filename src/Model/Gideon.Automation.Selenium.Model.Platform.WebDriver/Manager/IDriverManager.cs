namespace Gideon.Automation.Selenium.Model.Platform.WebDriver.Manager;

public interface IDriverManager
{
	void Init();

	void Close();

	string GetScreenShotPath();
}
