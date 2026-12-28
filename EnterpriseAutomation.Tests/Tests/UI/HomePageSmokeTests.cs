using EnterpriseAutomation.Framework.Drivers;
using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Framework.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace EnterpriseAutomation.Tests.Tests.UI
{
    public class HomePageSmokeTests
    {
        private IWebDriver? _driver;
        private readonly TestSettings _settings = TestSettings.Load();

        [SetUp]
        public void Setup()
        {
            _driver = new WebDriverFactory().Create(_settings.Browser,_settings.Headless, _settings.RemoteUrl);
        }
        private void SignIn()
        {
            Assert.That(_settings.UserEmail, Is.Not.Null.And.Not.Empty, "UserEmail is not configured");
            Assert.That(_settings.UserPassword, Is.Not.Null.And.Not.Empty, "UserPassword is not configured");

            var login = new LoginPage(_driver!);
            login.open(_settings.BaseUrl);
            login.SignIn(_settings.UserEmail!, _settings.UserPassword!);

            Assert.That(new HomePage(_driver!).IsSignedIn, Is.True, "Sign-in failed");
        }

        [Test]
        public void HomePage_WhenOpened_ShowsBrand()
        {
            
            _driver!.Navigate().GoToUrl(_settings.BaseUrl);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var logo = wait.Until(d => {
                var image = d.FindElement(By.CssSelector("a.navbar-brand img"));
                return image.Displayed ? image : null;
                });
            Assert.That(logo!.GetDomAttribute("alt"), Is.EqualTo("Conduit"));
        }

        [Test]
        public void Login_WithUnknownUser_ShowsErrorMessage()
        {
            var signInPage = new LoginPage(_driver);
            signInPage.open("https://demo.realworld.show/");
            signInPage.SignIn("bhimesh@example.com", "wrongpassword");
            Assert.That(signInPage.GetErrorMessage(), Is.Not.Empty);
        }

        [Test]
        public void Login_WithValidUser_SuccessfullySignsIn()
        {
            var username = Guid.NewGuid().ToString("N")[..12];
            var email = $"{username}@example.com";
            var password = Guid.NewGuid().ToString("N");

            var signUpPage = new SignUpPage(_driver);
            signUpPage.Open(_settings.BaseUrl);
            signUpPage.SignUp(username, email, password);

            var home = new HomePage(_driver);
            Assert.That(home.IsSignedIn, Is.True, "Sign Up failed");

            ((IJavaScriptExecutor)_driver).ExecuteScript("window.localStorage.clear();");

            var login = new LoginPage(_driver);
            login.open(_settings.BaseUrl);
            login.SignIn(email, password);

            Assert.That(home.IsSignedIn, Is.True, "Login failed");
        }

        [Test]
        public void PublishArticle_WhenSignedIn_ShowsTitle()
        {
            SignIn();

            var editor = new NewArticlePage(_driver!);
            editor.Open(_settings.BaseUrl);
            var title = $"Test article";
            editor.CreateArticle(title, "A description", "The body", "automation");

            Assert.That(new ArticlePage(_driver!).GetTitle(), Is.EqualTo(title));
        }

        [TearDown]
        public void TearDown()
        {
            _driver?.Dispose();
        }
    }
}
