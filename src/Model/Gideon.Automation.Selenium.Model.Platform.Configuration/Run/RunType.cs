namespace Gideon.Automation.Selenium.Model.Platform.Configuration.Run;

[JsonConverter(typeof(StringEnumConverter))]
public enum RunType
{
	SeleniumGrid = 2,
	Local = 4,
	Kobiton = 6
}
