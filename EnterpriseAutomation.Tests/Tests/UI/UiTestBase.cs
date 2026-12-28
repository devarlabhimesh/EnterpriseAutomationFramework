using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Drivers;
using NUnit.Framework;
using OpenQA.Selenium;

namespace EnterpriseAutomation.Tests.UI;

public abstract class UiTestBase
{
    protected TestSettings Settings { get; } = TestSettings.Load();
    protected IWebDriver Driver { get; private set; } = null!;

    [SetUp]
    public void StartBrowser() =>
        Driver = new WebDriverFactory().Create(
            Settings.Browser, Settings.Headless, Settings.RemoteUrl);

    [TearDown]
    public void CloseBrowser() => Driver?.Dispose();
}