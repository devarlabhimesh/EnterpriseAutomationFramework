using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseAutomation.Framework.Pages
{
    public class HomePage(IWebDriver driver)
    {
        private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(10));

        public bool IsSignedIn => _wait.Until(d => d.FindElement(By.CssSelector("a[href='/settings']"))).Displayed;
    }
}
