using Gideon.Automation.Selenium.Model.Platform.Configuration.Kobiton;

namespace Gideon.Automation.Selenium.Platform.Configuration.Kobiton;

public class KobitonSettings : IKobitonSettings
{
	public string HostUri { get; set; }

	public string SessionName { get; set; }

	public string DeviceName { get; set; }

	public KobitonCredentials KobitonCredentials { get; set; }
}
