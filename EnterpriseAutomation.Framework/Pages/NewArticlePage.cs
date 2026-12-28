using OpenQA.Selenium;


namespace EnterpriseAutomation.Framework.Pages
{
    public class NewArticlePage(IWebDriver driver) : BasePage(driver)
    {
        private static readonly By articleName = By.XPath("//input[@name = 'title']");
        private static readonly By articleDescription = By.XPath("//input[@name = 'description']");
        private static readonly By articleBody = By.XPath("//textarea[@name = 'body']");
        private static readonly By articleTags = By.XPath("//input[@placeholder = 'Enter tags']");
        private static readonly By publishArticle = By.XPath("//button[normalize-space() = 'Publish Article']");

        public void Open(string baseUrl)
        {
            Visit(baseUrl, "editor");
        }

        public void CreateArticle(string title, string description, string body, string tags)
        {
            EnterText(articleName, title);
            EnterText(articleDescription, description);
            EnterText(articleBody, body);
            EnterText(articleTags, tags + Keys.Enter);
            Click(publishArticle);
        }
    }

}
