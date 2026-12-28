using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Tests.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace EnterpriseAutomation.Tests.Tests.UI
{
    
    public class AuthTests : UiTestBase
    {
        [Category("Regression")]
        [Test]
        public void Login_WithUnknownUser_ShowsErrorMessage()
        {
            var signInPage = new LoginPage(Driver);
            signInPage.open("https://demo.realworld.show/");
            signInPage.SignIn("bhimesh@example.com", "wrongpassword");
            Assert.That(signInPage.GetErrorMessage(), Is.Not.Empty);
        }

        [Category("Smoke")]
        [Test]
        public void Login_WithValidUser_SuccessfullySignsIn()
        {
            var username = Guid.NewGuid().ToString("N")[..12];
            var email = $"{username}@example.com";
            var password = Guid.NewGuid().ToString("N");

            var signUpPage = new SignUpPage(Driver);
            signUpPage.Open(Settings.BaseUrl);
            signUpPage.SignUp(username, email, password);

            var home = new HomePage(Driver);
            Assert.That(home.IsSignedIn, Is.True, "Sign Up failed");

            ((IJavaScriptExecutor)Driver).ExecuteScript("window.localStorage.clear();");

            var login = new LoginPage(Driver);
            login.open(Settings.BaseUrl);
            login.SignIn(email, password);

            Assert.That(home.IsSignedIn, Is.True, "Login failed");
        }
    }
}
