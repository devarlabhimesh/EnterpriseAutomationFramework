using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Tests.UI;
using OpenQA.Selenium;


namespace EnterpriseAutomation.Tests.Tests.UI
{
    
    public class AuthTests : UiTestBase
    {
        [Category("Regression")]
        private static IEnumerable<TestCaseData> InvalidLogins()
        {
            yield return new TestCaseData("nobody-91827@example.com", "wrong-password")
                .SetArgDisplayNames("UnknownEmail");
            yield return new TestCaseData("nobody+tag-91827@example.com", "P@ss w0rd!#")
                .SetArgDisplayNames("SpecialCharacters");
        }

        [TestCaseSource(nameof(InvalidLogins))]
        public void Login_WithInvalidCredentials_ShowsError(string email, string password)
        {
            var page = new LoginPage(Driver);
            page.open(Settings.BaseUrl);
            page.SignIn(email, password);

            Assert.That(page.GetErrorMessage(), Is.Not.Empty);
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
