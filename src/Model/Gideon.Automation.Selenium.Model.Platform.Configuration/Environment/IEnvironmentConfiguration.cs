using Gideon.Automation.Selenium.Model.Platform.Configuration.Run;

namespace Gideon.Automation.Selenium.Model.Platform.Configuration.Environment;

public interface IEnvironmentConfiguration : IHostUri
{
	RunType RunType { get; }
}
