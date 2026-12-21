using Gideon.Automation.Selenium.Model.Platform.Configuration.Run;
using Gideon.Automation.Selenium.Domain.Autofac;
using Gideon.Automation.Selenium.Model.Platform.Configuration.Environment;
using Gideon.Automation.Selenium.Platform.Autofac;
using Gideon.Automation.Selenium.Platform.Configuration.Run;

namespace Gideon.Automation.Bootstrap;

public class Bootstraper
{
	private ContainerBuilder _builder;

	public ContainerBuilder Builder => _builder ??= new ContainerBuilder();

	public void ConfigureServices(IConfigurationBuilder configurationBuilder)
	{
		var configurationRoot = configurationBuilder.Build();
		Builder.Register<ILogger>((c, p) => new LoggerConfiguration()
			.WriteTo.File(
				$"Logs/log_{DateTime.UtcNow:yyyy_MM_dd_HH_mm_ss}_{Guid.NewGuid():N}.txt",
				LogEventLevel.Verbose,
				"{Timestamp:dd-MM-yyyy HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
			.CreateLogger())
			.SingleInstance();

		Builder.Register(c =>
		{
			var settings = new RunSettings();
			configurationRoot.Bind("RunSettings", settings);
			settings.RunType = c.Resolve<IEnvironmentConfiguration>().RunType;
			return settings;
		}).As<IRunSettings>().SingleInstance();

		Builder.RegisterModule<DomainModule>();
		Builder.RegisterModule<SeleniumPlatformModule>();
	}
}

