using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace EnterpriseAutomation.Framework.Pages
{
    public class HomePage(IWebDriver driver) : BasePage(driver)
    {
        private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(10));

        public bool IsSignedIn => Find(By.CssSelector("a[href='/settings']")).Displayed;
    }
}
