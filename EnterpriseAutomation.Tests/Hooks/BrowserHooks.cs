using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Drivers;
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
        if (scenario.TestError is null || _driver is not ITakesScreenshot camera) return;

        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory,
            $"failure-{Guid.NewGuid():N}.png");
        camera.GetScreenshot().SaveAsFile(path);
        TestContext.AddTestAttachment(path);
    }

    [AfterScenario]
    public void CloseBrowser() => _driver?.Dispose();
}