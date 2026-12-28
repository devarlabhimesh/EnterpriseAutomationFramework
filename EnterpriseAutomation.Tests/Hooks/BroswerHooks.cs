using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Drivers;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;

namespace EnterpriseAutomation.Tests.Hooks;

[Binding]
public sealed class BrowserHooks(IObjectContainer container)
{
    private IWebDriver? _driver;

    [BeforeScenario]
    public void StartBrowser()
    {
        var settings = TestSettings.Load();
        _driver = new WebDriverFactory().Create(
            settings.Browser, settings.Headless, settings.RemoteUrl);

        container.RegisterInstanceAs(settings);
        container.RegisterInstanceAs<IWebDriver>(_driver);
    }

    [AfterScenario]
    public void CloseBrowser() => _driver?.Dispose();
}