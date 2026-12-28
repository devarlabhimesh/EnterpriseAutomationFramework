using EnterpriseAutomation.Tests.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace EnterpriseAutomation.Tests.Tests.UI
{
    [Category("Smoke")]
    public class HomeTests : UiTestBase
    {
        [Test]
        public void HomePage_WhenOpened_ShowsBrand()
        {

            Driver!.Navigate().GoToUrl(Settings.BaseUrl);
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var logo = wait.Until(d => {
                var image = d.FindElement(By.CssSelector("a.navbar-brand img"));
                return image.Displayed ? image : null;
            });
            Assert.That(logo!.GetDomAttribute("alt"), Is.EqualTo("Conduit"));
        }
    }
}
