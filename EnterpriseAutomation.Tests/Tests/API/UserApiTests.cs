using EnterpriseAutomation.Framework.Configuration;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace EnterpriseAutomation.Tests.Tests.API
{
    [Category("API")]
    public class UserApiTests
    {
        [Test]
        public async Task LoginWithValidUser()
        {
            var settings = TestSettings.Load();
            var client = new RestClient(settings.ApiUrl);
            var request = new RestRequest("users/login", Method.Post);
            request.AddJsonBody(new
            {
                user = new
                {
                    email = settings.UserEmail,
                    password = settings.UserPassword
                }
            });

            var response = await client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Does.Contain("token"));
        }


        [Test]
        public async Task Article_CanBeCreatedReadAndDeleted()
        {
            var settings = TestSettings.Load();
            using var client = new RestClient(settings.ApiUrl);

            // 1. Log in and take the token
            var login = new RestRequest("users/login", Method.Post);
            login.AddJsonBody(new { user = new { email = settings.UserEmail, password = settings.UserPassword } });
            var loginResponse = await client.ExecuteAsync(login);
            var token = JsonDocument.Parse(loginResponse.Content!)
                .RootElement.GetProperty("user").GetProperty("token").GetString();
            var auth = $"Token {token}";

            // 2. Create
            var title = $"API article {Guid.NewGuid():N}";
            var create = new RestRequest("articles", Method.Post);
            create.AddHeader("Authorization", auth);
            create.AddJsonBody(new
            {
                article = new { title, description = "Test", body = "Test body", tagList = new[] { "automation" } }
            });
            var created = await client.ExecuteAsync(create);
            Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created), created.Content);
            var slug = JsonDocument.Parse(created.Content!)
                .RootElement.GetProperty("article").GetProperty("slug").GetString();

            // 3. Read
            var get = new RestRequest($"articles/{slug}", Method.Get);
            get.AddHeader("Authorization", auth);
            var found = await client.ExecuteAsync(get);
            Assert.That(found.Content, Does.Contain(title));

            // 4. Update
            var update = new RestRequest($"articles/{slug}", Method.Put);
            update.AddHeader("Authorization", auth);
            update.AddJsonBody(new { article = new { body = "Updated body" } });
            var updated = await client.ExecuteAsync(update);
            Assert.That(updated.StatusCode, Is.EqualTo(HttpStatusCode.OK), updated.Content);
            Assert.That(updated.Content, Does.Contain("Updated body"));

            // 5. Delete
            var delete = new RestRequest($"articles/{slug}", Method.Delete);
            delete.AddHeader("Authorization", auth);
            var deleted = await client.ExecuteAsync(delete);
            Assert.That(deleted.IsSuccessful, Is.True, deleted.Content);
        }

        [Test]
        public async Task CreateArticle_WithoutToken_ReturnsUnauthorized()
        {
            var settings = TestSettings.Load();
            using var client = new RestClient(settings.ApiUrl);

            var request = new RestRequest("articles", Method.Post);
            request.AddJsonBody(new { article = new { title = "x", description = "x", body = "x" } });

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), response.Content);
        }

        [Test]
        public async Task GetArticle_ThatDoesNotExist_ReturnsNotFound()
        {
            using var client = new RestClient(TestSettings.Load().ApiUrl);
            var request = new RestRequest($"articles/no-such-{Guid.NewGuid():N}");

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
        }

        [Test]
        public async Task Login_WithEmptyPassword_ReturnsValidationError()
        {
            var settings = TestSettings.Load();
            using var client = new RestClient(settings.ApiUrl);
            var request = new RestRequest("users/login", Method.Post);
            request.AddJsonBody(new { user = new { email = settings.UserEmail, password = "" } });

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity), response.Content);
        }

        [Test]
        public async Task GetTags_ReturnsAnArrayOfTags()
        {
            using var client = new RestClient(TestSettings.Load().ApiUrl);

            var response = await client.ExecuteAsync(new RestRequest("tags"));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            var tags = JsonDocument.Parse(response.Content!).RootElement.GetProperty("tags");
            Assert.That(tags.ValueKind, Is.EqualTo(JsonValueKind.Array));
        }
    }
}