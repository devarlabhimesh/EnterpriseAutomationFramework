using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Framework.Pages.Components;
using OpenQA.Selenium;

namespace EnterpriseAutomation.Framework.Workflows;

public class AuthWorkflow(IWebDriver driver, TestSettings settings)
{
    public void SignIn()
    {
        if (string.IsNullOrWhiteSpace(settings.UserEmail) ||
            string.IsNullOrWhiteSpace(settings.UserPassword))
            throw new InvalidOperationException("UserEmail or UserPassword is not configured.");

        var login = new LoginPage(driver);
        login.open(settings.BaseUrl);
        login.SignIn(settings.UserEmail, settings.UserPassword);

        if (!new NavBar(driver).IsSignedIn)
            throw new InvalidOperationException("Sign-in failed.");
    }
}