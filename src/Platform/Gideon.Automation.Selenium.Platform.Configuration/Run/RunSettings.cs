using Gideon.Automation.Selenium.Model.Platform.Configuration.Kobiton;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Run;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Selenium;


namespace Gideon.Automation.Selenium.Platform.Configuration.Run;

public class RunSettings : IRunSettings
{
	public ISeleniumGrid SeleniumGrid { get; set; } = new Selenium.SeleniumGrid();

	public IKobitonSettings KobitonSettings { get; set; } = new Kobiton.KobitonSettings();

	[JsonConverter(typeof(StringEnumConverter))]
	public RunType RunType { get; set; }
}
