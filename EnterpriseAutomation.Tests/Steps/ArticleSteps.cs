using EnterpriseAutomation.Framework.Configuration;
using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Framework.Workflows;
using OpenQA.Selenium;
using Reqnroll;

namespace EnterpriseAutomation.Tests.Steps;

[Binding]
public sealed class ArticleSteps(IWebDriver driver, TestSettings settings, ArticleContext context)
{
    [Given("I am signed in")]
    public void SignIn() => new AuthWorkflow(driver, settings).SignIn();

    [When("I publish an article")]
    public void Publish(Table table)
    {
        var row = table.Rows[0];
        context.Title = $"{row["title"]} {Guid.NewGuid():N}";

        var editor = new NewArticlePage(driver);
        editor.Open(settings.BaseUrl);
        editor.CreateArticle(context.Title, row["description"], row["body"], row["tag"]);
    }

    [Then("the article page shows my title")]
    public void VerifyTitle() =>
        Assert.That(new ArticlePage(driver).GetTitle(), Is.EqualTo(context.Title));
}