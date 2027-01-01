using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Drivers;
using EnterpriseAutomation.Tests.Support;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;

namespace EnterpriseAutomation.Tests.Hooks;

[Binding]
public sealed class BrowserHooks(IObjectContainer container, ScenarioContext scenario)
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

    [AfterScenario(Order = 1)]
    public void CaptureFailure()
    {
        if (scenario.TestError is not null && _driver is not null)
            FailureEvidence.Save(_driver);
    }

    [AfterScenario]
    public void CloseBrowser() => _driver?.Dispose();
}