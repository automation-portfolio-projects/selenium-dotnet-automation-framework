using Reqnroll.Autofac;

namespace Gideon.Automation.xUnit.Tests.Hooks;

public class TestDependencies
{
	[ScenarioDependencies]
	public static ContainerBuilder CreateContainerBuilder()
	{
		var builder = new Bootstraper();
		builder.ConfigureServices(GetConfiguration());
		builder.Builder.RegisterTypes(
			typeof(TestDependencies)
				.Assembly.GetTypes()
				.Where(t => Attribute.IsDefined(t, typeof(BindingAttribute)))
				.ToArray()).InstancePerLifetimeScope();
		return builder.Builder;
	}

	private static IConfigurationBuilder GetConfiguration() => new ConfigurationBuilder()
			.AddJsonFile("default.runsettings.json")
			.AddJsonFile("environments.json", optional: true, reloadOnChange: true)
			.AddJsonFile("environment.json", optional: true, reloadOnChange: true)
			.AddJsonFile("runsettings.json", optional: true, reloadOnChange: true)
			.AddJsonFile("gmailconfiguration.json", optional: true, reloadOnChange: true);
}
