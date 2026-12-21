using Gideon.Automation.Selenium.Model.Platform.Configuration.Kobiton;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Selenium;

namespace Gideon.Automation.Selenium.Model.Platform.Configuration.Run;

public interface IRunSettings
{
	ISeleniumGrid SeleniumGrid { get; set; }
	IKobitonSettings KobitonSettings { get; set; }
	RunType RunType { get; set; }
}
