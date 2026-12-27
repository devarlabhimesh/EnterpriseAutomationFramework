using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseAutomation.Framework.Pages
{
    public class LoginPage
    {
        private static readonly By EmailInput = By.CssSelector("input[name = 'email']");
        private static readonly By PasswordInput = By.CssSelector("input[name = 'password']");
        private static readonly By SignInButton = By.CssSelector("button[type = 'submit']");
        private static readonly By ErrorItem = By.CssSelector(".error-messages li");

        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void open(string baseUrl)
        {
            _driver.Navigate().GoToUrl(new Uri(new Uri(baseUrl), "login"));
        }

        public void SignIn(string email, string password)
        {
            _wait.Until(d => d.FindElement(EmailInput)).SendKeys(email);
            _driver.FindElement(PasswordInput).SendKeys(password);
            _wait.Until(d => {
                var button = d.FindElement(SignInButton);
                return button.Enabled ? button : null;
            }).Click(); 
        }

        public string GetErrorMessage()
        {
            var errorElement = _wait.Until(d => d.FindElement(ErrorItem));
            return errorElement.Text;
        }
    }
}
