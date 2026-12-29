using EnterpriseAutomation.Framework.Pages;
using EnterpriseAutomation.Framework.Workflows;
using EnterpriseAutomation.Tests.UI;
using RestSharp;
using System.Text.Json;

namespace EnterpriseAutomation.Tests.Tests.UI;

[Category("Regression")]
public class ArticleUiApiTests : UiTestBase
{
    [Test]
    public async Task ArticleCreatedByApi_IsShownInBrowser()
    {
        using var client = new RestClient(Settings.ApiUrl);

        // Arrange: log in and create the article by API
        var login = new RestRequest("users/login", Method.Post);
        login.AddJsonBody(new { user = new { email = Settings.UserEmail, password = Settings.UserPassword } });
        var loginResponse = await client.ExecuteAsync(login);
        var token = JsonDocument.Parse(loginResponse.Content!)
            .RootElement.GetProperty("user").GetProperty("token").GetString();

        var title = $"Mixed article {Guid.NewGuid():N}";
        var create = new RestRequest("articles", Method.Post);
        create.AddHeader("Authorization", $"Token {token}");
        create.AddJsonBody(new { article = new { title, description = "Test", body = "Test body" } });
        var created = await client.ExecuteAsync(create);
        Assert.That(created.IsSuccessful, Is.True, created.Content);
        var slug = JsonDocument.Parse(created.Content!)
            .RootElement.GetProperty("article").GetProperty("slug").GetString();

        try
        {
            // Act: open it in the browser
            new AuthWorkflow(Driver, Settings).SignIn();
            Driver.Navigate().GoToUrl(new Uri(new Uri(Settings.BaseUrl), $"article/{slug}"));

            // Assert
            Assert.That(new ArticlePage(Driver).GetTitle(), Is.EqualTo(title));
        }
        finally
        {
            // Cleanup
            var delete = new RestRequest($"articles/{slug}", Method.Delete);
            delete.AddHeader("Authorization", $"Token {token}");
            await client.ExecuteAsync(delete);
        }
    }
}