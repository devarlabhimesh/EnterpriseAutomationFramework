using OpenQA.Selenium;

namespace EnterpriseAutomation.Framework.Pages.Components;

public class NavBar(IWebDriver driver) : BasePage(driver)
{
    public bool IsSignedIn => Find(By.CssSelector("a[href='/settings']")).Displayed;
}