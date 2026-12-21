namespace Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver;

public interface IWebDriver : IDisposable
{
	void Get(string url);
	string GetUrl();
	void Close();
	void Refresh();
	void SetDisplaySize(int x, int y);
}
