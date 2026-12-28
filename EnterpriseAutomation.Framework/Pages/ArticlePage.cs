using OpenQA.Selenium;

namespace EnterpriseAutomation.Framework.Pages;

public class ArticlePage(IWebDriver driver) : BasePage(driver)
{
    public string GetTitle() => Find(By.CssSelector(".article-page h1")).Text;
}