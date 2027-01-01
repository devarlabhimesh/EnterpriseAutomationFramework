using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Drivers;
using EnterpriseAutomation.Tests.Support;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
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
    public void CloseBrowser()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed && Driver is not null)
                FailureEvidence.Save(Driver);
        }
        finally
        {
            Driver?.Dispose();
        }
    }
}