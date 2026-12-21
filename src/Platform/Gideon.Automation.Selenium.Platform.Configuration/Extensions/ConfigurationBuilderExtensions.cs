namespace Gideon.Automation.Selenium.Platform.Configuration.Extensions;

public static class ConfigurationBuilderExtensions
{
	public static IConfigurationBuilder UseDefaultEnvironmentConfiguration(
		this IConfigurationBuilder builder) => builder.AddJsonFile(
			$"default.tbd.configuration.json",
			true,
			true);

	public static IConfigurationBuilder UseDefaultRunSettings(
		this IConfigurationBuilder builder) => builder.AddJsonFile(
			"default.runsettings.json",
			true,
			true);
}
