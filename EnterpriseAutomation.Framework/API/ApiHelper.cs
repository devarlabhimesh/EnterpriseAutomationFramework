using System.Text.Json;
using EnterpriseAutomation.Framework.Configuration;
using RestSharp;

namespace EnterpriseAutomation.Framework.API;

public static class ApiHelper
{
    public static async Task<string> GetTokenAsync(RestClient client, TestSettings settings)
    {
        var request = new RestRequest("users/login", Method.Post);
        request.AddJsonBody(new { user = new { email = settings.UserEmail, password = settings.UserPassword } });

        var response = await client.ExecuteAsync(request);
        if (!response.IsSuccessful)
            throw new InvalidOperationException($"API login failed: {response.StatusCode} {response.Content}");

        return JsonDocument.Parse(response.Content!)
            .RootElement.GetProperty("user").GetProperty("token").GetString()!;
    }
}