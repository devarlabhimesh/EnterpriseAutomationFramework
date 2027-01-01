using EnterpriseAutomation.Framework.Drivers;
using Microsoft.Extensions.Configuration;

namespace EnterpriseAutomation.Framework.Configuration
{
    public class TestSettings
    {
        public string BaseUrl { get; init; } = "";
        public string ApiUrl { get; init; } = "";
        public bool Headless { get; init; }
        public int TimeoutSeconds { get; init; } = 30;
        public BrowserType Browser { get; init; } = BrowserType.Chrome;
        public string? RemoteUrl { get; init; }
        public string? UserEmail { get; init; }
        public string? UserPassword { get; init; }
        public static TestSettings Load()
        {
            var settings = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Local.json",optional: true)
                .AddEnvironmentVariables("CONDUIT_")
                .Build()
                .Get<TestSettings>();

            if (string.IsNullOrWhiteSpace(settings?.BaseUrl))
            {
                throw new InvalidOperationException("BaseUrl is missing");
            }

            return settings;
        }
    }
}
