using OpenQA.Selenium;

namespace EnterpriseAutomation.Tests.Support;

public static class FailureEvidence
{
    public static void Save(IWebDriver driver)
    {
        var name = Path.Combine(TestContext.CurrentContext.WorkDirectory,
            $"failure-{Guid.NewGuid():N}");
        var js = (IJavaScriptExecutor)driver;

        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(name + ".png");
        File.WriteAllText(name + ".html", driver.PageSource);
        const string script = """
    const app = window.__conduit_debug__;
    const calls = performance.getEntriesByType('resource')
        .filter(r => r.name.includes('/api/'))
        .map(r => r.responseStatus + ' ' + r.name);
    return ['Auth state: ' + app?.getAuthState(),
            'Token saved: ' + !!app?.getToken(),
            ...calls].join('\n');
    """;
        File.WriteAllText(name + ".txt", $"URL: {driver.Url}\n{js.ExecuteScript(script)}");

        TestContext.AddTestAttachment(name + ".png");
        TestContext.AddTestAttachment(name + ".html");
        TestContext.AddTestAttachment(name + ".txt");
    }
}