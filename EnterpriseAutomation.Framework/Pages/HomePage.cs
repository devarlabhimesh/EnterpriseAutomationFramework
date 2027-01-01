using EnterpriseAutomation.Framework.Pages.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace EnterpriseAutomation.Framework.Pages
{
    public class HomePage(IWebDriver driver) : BasePage(driver)
    {
        public bool IsSignedIn => new NavBar(Driver).IsSignedIn;
    }
}
