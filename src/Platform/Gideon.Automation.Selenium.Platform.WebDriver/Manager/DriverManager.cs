//using System;
//using eToro.AutomationFramework.Extensions.Enums;
//using eToro.AutomationFramework.Model.Platform.Configuration.Run;
//using eToro.AutomationFramework.Model.Platform.WebDriver.Manager;
//using Newtonsoft.Json;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Chrome;
//using OpenQA.Selenium.Remote;
//using Serilog;

//namespace eToro.AutomationFramework.Platform.WebDriver.Manager
//{
//    public class DriverManager : IDriverManager
//    {
//        private readonly ILogger _logger;
//        private readonly IRunSettings _runSettings;

//        public DriverManager(
//            ILogger logger,
//            IRunSettings runSettings)
//        {
//            _logger = logger;
//            _runSettings = runSettings;
//        }

//        public IWebDriver Init()
//        {
//            _logger.Information($"Init Driver with settings: " +
//                                $"{JsonConvert.SerializeObject(_runSettings)}.");
//            var ciRunType = Environment.GetEnvironmentVariable("testrun.runtype");
//            var runType = string.IsNullOrEmpty(ciRunType)
//                ? _runSettings.RunType
//                : ciRunType.ToEnum<RunType>();
//            _logger.Information($"Run Type is {runType}.");
//            return runType switch
//            {
//                RunType.SeleniumGrid => InitSeleniumGrid(),
//                RunType.Local => InitLocalRun(),
//                RunType.Kobiton => InitLocalRun(),
//                _ => throw new ArgumentOutOfRangeException()
//            };
//        }

//        public void Close()
//        {
//            throw new System.NotImplementedException();
//        }

//        public string GetScreenShotPath()
//        {
//            throw new System.NotImplementedException();
//        }

//        private IWebDriver InitSeleniumGrid()
//        {
//            _logger.Information("Starting Init Selenium Grid.");
//            var chromeOptions = GetChromeOptions();
//            chromeOptions.AddAdditionalCapability("browser", "chrome", true);
//            var remoteWebDriver = new RemoteWebDriver(
//                new Uri(_runSettings.SeleniumGrid.HostUri),
//                chromeOptions.ToCapabilities(),
//                TimeSpan.FromMinutes(5));
//            remoteWebDriver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromMinutes(2);
//            _logger.Information("Finished Init Selenium Grid.");
//            return remoteWebDriver;
//        }

//        private IWebDriver InitLocalRun()
//        {
//            _logger.Information("Starting Init Local Run.");
//            var chromeOptions = GetChromeOptions();
//            var chromeService = ChromeDriverService.CreateDefaultService(AppDomain.CurrentDomain.BaseDirectory);
//            chromeService.EnableVerboseLogging = true;
//            chromeService.LogPath = $"{AppDomain.CurrentDomain.BaseDirectory}/Logs/chrome_client_logs_{DateTime.UtcNow:yyyy_MM_dd_hh_mm_ss}.txt";
//            var driver = new ChromeDriver(
//                chromeService,
//                chromeOptions,
//                TimeSpan.FromMinutes(5));
//            driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromMinutes(6);
//            driver.Manage().Timeouts().PageLoad = TimeSpan.FromMinutes(6);
//            _logger.Information("Finished Init Local Run.");
//            return driver;
//        }

//        private ChromeOptions GetChromeOptions()
//        {
//            _logger.Information("Starting Get Chrome Options.");
//            var options = new ChromeOptions();
//            options.AddArgument("--allow-running-insecure-content");
//            options.AddArgument("test-type");
//            options.AddArgument("--disable-extensions");
//            options.AddArguments($"--window-size={_displaySizeX},{_displaySizeY}");
//            options.AddArgument("disable-infobars");
//            options.AddArgument("no-sandbox");
//            options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/64.0.3282.186 Safari/537.36 FGE5GDWER1XZOPIMLW8OE");
//            options.AddUserProfilePreference("credentials_enable_service", false);
//            options.SetLoggingPreference(LogType.Client, LogLevel.All);
//            var isHeadless = Environment.GetEnvironmentVariable("testrun.chrome.headless");
//            if (bool.TryParse(isHeadless, out _))
//            {
//                options.AddArgument("--headless");
//                _logger.Information($"Headless parameter has {isHeadless} value.");
//            }

//            _logger.Information("Finished Get Chrome Options.");
//            return options;
//        }
//    }
//}
