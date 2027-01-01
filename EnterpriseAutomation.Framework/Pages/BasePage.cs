using EnterpriseAutomation.Framework.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EnterpriseAutomation.Framework.Pages
{
    public abstract class BasePage(IWebDriver driver)
    {
        private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(TestSettings.Load().TimeoutSeconds));
        protected IWebDriver Driver { get; } = driver;

        protected void Visit(string baseUrl, string path)
        {
            Driver.Navigate().GoToUrl(new Uri(new Uri(baseUrl), path));
        }

        protected IWebElement Find(By locator)
        {
            return _wait.Until(d => d.FindElement(locator));
        }

        protected void EnterText(By locator, string text)
        {
            Find(locator).SendKeys(text);
        }

        protected void Click(By locator)
        {
            _wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            }).Click();
        }
    }
}
