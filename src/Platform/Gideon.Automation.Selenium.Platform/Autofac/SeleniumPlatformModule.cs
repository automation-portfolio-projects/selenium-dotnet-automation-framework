using AutofacModule = Autofac.Module;

using Gideon.Automation.Selenium.Model.Platform.Configuration.Environment;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Run;
using Gideon.Automation.Selenium.Platform.Configuration.Environment;

using Microsoft.Extensions.Configuration;

using Autofac;
namespace Gideon.Automation.Selenium.Platform.Autofac;

public class SeleniumPlatformModule : AutofacModule
{
	private static IConfigurationRoot _configurationRoot;
	private static IConfigurationRoot ConfigurationRoot
			=> _configurationRoot
			??= GetConfigurationBuilder().Build();

	protected override void Load(ContainerBuilder builder)
	{
		base.Load(builder);

		RegisterEnvironment(builder);
		RegisterSelenium(builder);
	}

	private void RegisterSelenium(ContainerBuilder builder) => builder.RegisterType<WebDriver>().As<Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver.IWebDriver>().SingleInstance();

	private static void RegisterEnvironment(
		ContainerBuilder builder)
	{
		var environmentConfigurations = new List<EnvironmentConfiguration>();
		ConfigurationRoot.Bind("AutomationEnvironments", environmentConfigurations);

		var environmentConfiguration = environmentConfigurations.Single(i => i.Tag == GetEnvironmentTag());
		ConfigurationRoot.Bind("EnvironmentConfiguration", environmentConfiguration);
		builder.Register(_ =>
		{
			environmentConfiguration.RunType = GetRunType();
			return environmentConfiguration;
		})
		  .As<IEnvironmentConfiguration>()
		  .SingleInstance();
	}

	private static string GetEnvironmentTag()
	{
		string environmentConfigLabelFromPipeline = SystemConfiguration.TestRun.EnvironmentTag;
		string envTag = !string.IsNullOrEmpty(environmentConfigLabelFromPipeline)
		  ? environmentConfigLabelFromPipeline
		  : ConfigurationRoot.GetSection("EnvironmentTag").Value;
		SystemConfiguration.TestRun.SetEnvironmentVariable("TESTRUN_AUTOMATIONENVIRONMENTTAG", envTag);
		return envTag;
	}
	private static IConfigurationBuilder GetConfigurationBuilder()
	{
		var value = new ConfigurationBuilder()
			.SetBasePath(AppContext.BaseDirectory)
			.AddJsonFile("environments.json", optional: true, reloadOnChange: true)
			.AddJsonFile("environment.json", optional: true, reloadOnChange: true)
			.AddJsonFile("xunit.runner.json", optional: true, reloadOnChange: true)
			.AddJsonFile("reqnroll.json", optional: true, reloadOnChange: true);

		return value;
	}

	private static RunType GetRunType()
	{
		string runTypeFromEnvVar = SystemConfiguration.TestRun.AutomationRunType;
		string envTag = !string.IsNullOrEmpty(runTypeFromEnvVar)
		  ? runTypeFromEnvVar
		  : ConfigurationRoot.GetSection("RunType").Value;

		var runType = envTag.ToEnum<RunType>();

		return runType;
	}
}
