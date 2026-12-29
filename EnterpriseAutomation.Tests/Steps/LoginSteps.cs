using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Pages;
using OpenQA.Selenium;
using Reqnroll;

namespace EnterpriseAutomation.Tests.Steps;

[Binding]
public sealed class LoginSteps(IWebDriver driver, TestSettings settings)
{
    private readonly LoginPage _loginPage = new(driver);

    [Given("I am on the login page")]
    public void OpenLoginPage() => _loginPage.open(settings.BaseUrl);

    [When("I log in with email {string} and password {string}")]
    public void LogIn(string email, string password) => _loginPage.SignIn(email, password);

    [Then("I should see a login error message")]
    public void VerifyError() => Assert.That(_loginPage.GetErrorMessage(), Does.Contain("credentials invalid"));
}