namespace Gideon.Automation.Selenium.Model.Platform.Configuration.Kobiton;

public interface IKobitonSettings
{
	string HostUri { get; set; }
	string SessionName { get; set; }
	string DeviceName { get; set; }
	KobitonCredentials KobitonCredentials { get; set; }
}
