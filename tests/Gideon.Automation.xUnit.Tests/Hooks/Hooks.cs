using Gideon.Automation.Selenium.Model.Platform.Configuration.Environment;

using IWebDriver = Gideon.Automation.Selenium.Model.Platform.WebDriver.Driver.IWebDriver;

namespace Gideon.Automation.xUnit.Tests.Hooks;

[Binding]
public sealed class CommonHooks(
	FeatureContext featureContext,
	ILogger logger,
	IWebDriver webDriver,
	IEnvironmentConfiguration environmentConfiguration)
{
	private static string _featureTitle;
	private readonly FeatureContext _featureContext = featureContext;
	private readonly ILogger _logger = logger;
	private readonly IWebDriver _webDriver = webDriver;
	private readonly IEnvironmentConfiguration _environmentConfiguration = environmentConfiguration;

	[BeforeTestRun]
	public static void BeforeTestRun()
	{
		// Initialize Extent report before test starts
	}

	[AfterTestRun]
	public static void TearDownReport()
	{
		Log.Information("Start TearDownReport.");

		Log.Information("Finished TearDownReport.");
	}

	[AfterScenario]
	public void AfterScenario()
	{
		_logger.Information("Start AfterScenario. WebDriver closing.");
		try
		{
			_webDriver.Close();
			_logger.Information("Finished AfterScenario. _webDriver.Close().");
		}
		catch (Exception e)
		{
			_logger.Error($"Closing WebDriver. Exception: {e}.");
		}
	}

	[AfterStep]
	public void InsertReportingSteps()
	{

	}

	[BeforeScenario]
	public void Initialize()
	{
		_logger.Information($"Start Initialize BeforeScenario..");
		var ciEnvHostUri = Environment.GetEnvironmentVariable("testrun.environment.hosturi");
		if (!string.IsNullOrEmpty(ciEnvHostUri))
		{
			_environmentConfiguration.HostUri = ciEnvHostUri;
			_logger.Information($"_environmentConfiguration.HostUri: {_environmentConfiguration.HostUri}");
		}

		if (string.IsNullOrEmpty(_featureTitle) || _featureTitle != _featureContext.FeatureInfo.Title)
		{
			_featureTitle = _featureContext.FeatureInfo.Title;
		}
	}
}
