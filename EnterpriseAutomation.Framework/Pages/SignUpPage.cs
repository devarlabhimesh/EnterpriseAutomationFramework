using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseAutomation.Framework.Pages
{
    public class SignUpPage(IWebDriver driver)
    {
        private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(10));
        private static readonly By UsernameInput = By.Name("username");
        private static readonly By EmailInput = By.Name("email");
        private static readonly By PasswordInput = By.Name("password");
        private static readonly By SignUpButton = By.CssSelector("button[type='submit']");

        public void Open(string baseUrl)
        {
            driver.Navigate().GoToUrl(new Uri(new Uri(baseUrl), "register"));
        }

        public void SignUp(string username, string email, string password)
        {
            _wait.Until(d => d.FindElement(UsernameInput)).SendKeys(username);
            driver.FindElement(EmailInput).SendKeys(email);
            driver.FindElement(PasswordInput).SendKeys(password);
            driver.FindElement(SignUpButton).Click();
        }
    }
}
