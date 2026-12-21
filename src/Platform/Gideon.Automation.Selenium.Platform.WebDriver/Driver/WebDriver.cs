//using System;
//using System.Collections.Generic;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Chrome;
//using OpenQA.Selenium.Remote;
//using Serilog;
//using IJavaScriptExecutor = AutomationFramework.Model.Platform.WebDriver.Driver.IJavaScriptExecutor;

//namespace AutomationFramework.Platform.WebDriver.Driver
//{
//    public sealed class WebDriver : Model.Platform.WebDriver.Driver.IWebDriver, IJavaScriptExecutor, INative
//    {
//        private readonly IRunSettings _runSettings;
//        private readonly ILogger _logger;
//        private readonly Guid _sessionId;
//        private IWebDriver _nativeDriver;
//        private int _displaySizeX = 1920;
//        private int _displaySizeY = 1080;

//        public WebDriver(
//            IRunSettings runSettings,
//            ILogger logger)
//        {
//            _runSettings = runSettings;
//            _logger = logger;
//            _sessionId = Guid.NewGuid();
//        }

//        private bool IsRunning => _nativeDriver != null && _nativeDriver.Alive();

//        private IWebDriver NativeDriver
//        {
//            get
//            {
//                if (!IsRunning)
//                {
//                    _logger.Information($"Creating Driver. SessionId: {_sessionId}");
//                    _nativeDriver = InitDriver();
//                    _logger.Information($"Creating Driver. Status: finished.");
//                }

//                return _nativeDriver;
//            }
//        }

//        IWebElement INative.FindElement(Locator locator, int index) =>
//            NativeDriver.FindElement(locator.ToSeleniumLocator());

//        public IWebElement GetElement(Locator locator, int index) =>
//            NativeDriver.FindElement(locator.ToSeleniumLocator());

//        IReadOnlyCollection<IWebElement> INative.FindElements(Locator locator) =>
//            _nativeDriver.FindElements(locator.ToSeleniumLocator());

//        public IReadOnlyCollection<IWebElement> GetElements(Locator locator) =>
//            _nativeDriver.FindElements(locator.ToSeleniumLocator());

//        public void Get(string url) =>
//            NativeDriver.Navigate().GoToUrl(url);

//        public void Close()
//        {
//            _logger.Information($"Start WebDriver Close. SessionId: {_sessionId}");
//            _nativeDriver.Quit();
//            _logger.Information($"Finished WebDriver Close. SessionId: {_sessionId}");
//        }

//        public IWebDriver GetNativeDriver() =>
//            NativeDriver;

//        public void AcceptAlert() =>
//            _nativeDriver.SwitchTo().Alert().Accept();

//        public void TakeScreenShot(string fileName) =>
//            ((ITakesScreenshot)NativeDriver).GetScreenshot().SaveAsFile(fileName, ScreenshotImageFormat.Png);

//        object IJavaScriptExecutor.ExecuteScript(string script, params object[] args) =>
//            ((OpenQA.Selenium.IJavaScriptExecutor)NativeDriver).ExecuteScript(script, args);

//        public void Refresh() =>
//            NativeDriver.Navigate().Refresh();

//        public string GetScreenShotPath()
//        {
//            throw new NotImplementedException();
//        }

//        public void Dispose()
//        {
//            _logger.Information($"Start WebDriver Dispose. SessionId: {_sessionId}");
//            _nativeDriver?.Quit();
//            _logger.Information($"Finished WebDriver Dispose. SessionId: {_sessionId}");
//        }

//        public Screenshot TakeScreenshot()
//        {
//            return ((ITakesScreenshot)GetNativeDriver()).GetScreenshot();
//        }

//        public void SetDisplaySize(int x, int y)
//        {
//            _displaySizeX = x;
//            _displaySizeY = y;
//        }

//        private IWebDriver InitDriver() => CreateDriver();

//        private IWebDriver CreateDriver()
//        {
//            _logger.Information("Starting Create Driver.");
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




//    }
//}
