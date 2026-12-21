namespace Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver;

public interface IJavaScriptExecutor
{
	object ExecuteScript(string script, params object[] args);
}
