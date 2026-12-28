using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseAutomation.Framework.Pages
{
    public class LoginPage(IWebDriver driver):BasePage(driver)
    {

    
        private static readonly By EmailInput = By.CssSelector("input[name = 'email']");
        private static readonly By PasswordInput = By.CssSelector("input[name = 'password']");
        private static readonly By SignInButton = By.CssSelector("button[type = 'submit']");
        private static readonly By ErrorItem = By.CssSelector(".error-messages li");

    

       
        public void open(string baseUrl)
        {
            Visit(baseUrl, "login");
        }

        public void SignIn(string email, string password)
        {
            EnterText(EmailInput, email);
            EnterText(PasswordInput, password);
            Click(SignInButton);
        }

        public string GetErrorMessage()
        {
           return Find(ErrorItem).Text;
        }
    }
}
