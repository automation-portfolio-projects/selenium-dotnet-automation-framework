using Gideon.Automation.Selenium.Model.Platform.Configuration.Environment;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Run;

namespace Gideon.Automation.Selenium.Platform.Configuration.Environment;

public sealed class EnvironmentConfiguration : IEnvironmentConfiguration
{
	public string HostUri { get; set; }
	public string Tag { get; set; }
	public RunType RunType { get; set; }
}
