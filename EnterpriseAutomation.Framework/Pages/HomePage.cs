using EnterpriseAutomation.Framework.Pages.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace EnterpriseAutomation.Framework.Pages
{
    public class HomePage(IWebDriver driver) : BasePage(driver)
    {
        //private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(10));

        public bool IsSignedIn => new NavBar(driver).IsSignedIn;
    }
}
