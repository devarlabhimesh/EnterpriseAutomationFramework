using EnterpriseAutomation.Framework.Drivers;
using Microsoft.Extensions.Configuration;

namespace EnterpriseAutomation.Framework.Configuration
{
    public class TestSettings
    {
        public string BaseUrl { get; init; } = "";
        public bool Headless { get; init; }
        public BrowserType Browser { get; init; } = BrowserType.Chrome;
        public string RemoteUrl { get; init; }
        public static TestSettings Load()
        {
            var settings = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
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
