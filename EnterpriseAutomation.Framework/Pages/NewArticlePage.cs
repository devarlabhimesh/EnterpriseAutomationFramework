using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseAutomation.Framework.Pages
{
    public class NewArticlePage
    {
        private By articleName = By.XPath("//input[@name = 'title']");
        private By articleDecription = By.XPath("//input[@name = 'description']");
        private By articleBody = By.XPath("//textarea[@name = 'body']");
        private By articleTags = By.XPath("//input[@placeholder = 'Enter tags']");
        private By publishArticle = By.XPath("//button[@type = 'button']");
    }
}
