using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;

namespace EnterpriseAutomation.Framework.Drivers
{
    public class WebDriverFactory
    {
        public IWebDriver Create(BrowserType browser, bool headless, string? remoteUrl = null)
        {
            DriverOptions options = browser switch
            {
                BrowserType.Chrome => BuildChrome(headless),
                BrowserType.Edge => BuildEdge(headless),
                BrowserType.Firefox => BuildFirefox(headless),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser")
            };

            if (!string.IsNullOrWhiteSpace(remoteUrl))
                return new RemoteWebDriver(new Uri(remoteUrl), options);

            return options switch
            {
                ChromeOptions chrome => new ChromeDriver(chrome),
                EdgeOptions edge => new EdgeDriver(edge),
                FirefoxOptions firefox => new FirefoxDriver(firefox),
                _ => throw new InvalidOperationException("Unsupported options")
            };
        }
        private static ChromeOptions BuildChrome(bool headless = false)
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            if (headless)
            {
                options.AddArgument("--headless");
            }
            return options;
        }
        private static EdgeOptions BuildEdge(bool headless = false)
        {
            var options = new EdgeOptions();
            options.AddArgument("--window-size=1920,1080");
            if (headless)
            {
                options.AddArgument("--headless");
            }
            return options;
        }
        private static FirefoxOptions BuildFirefox(bool headless = false)
        {
            var options = new FirefoxOptions();
            options.AddArgument("--width=1920");
            options.AddArgument("--height=1080");
            if (headless)
            {
                options.AddArgument("--headless");
            }
            return options;
        }
    }
}
