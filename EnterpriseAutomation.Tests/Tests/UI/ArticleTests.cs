using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Framework.Workflows;
using EnterpriseAutomation.Tests.UI;


namespace EnterpriseAutomation.Tests.Tests.UI;

[Category("Regression")]
public class ArticleTests : UiTestBase
{
    [Test]
    public void PublishArticle_WhenSignedIn_ShowsTitle()
    {
        new AuthWorkflow(Driver, Settings).SignIn();
        var title = $"Test article {Guid.NewGuid():N}";

        var editor = new NewArticlePage(Driver);
        editor.Open(Settings.BaseUrl);
        editor.CreateArticle(title, "A description", "The body", "automation");

        Assert.That(new ArticlePage(Driver).GetTitle(), Is.EqualTo(title));
    }

}