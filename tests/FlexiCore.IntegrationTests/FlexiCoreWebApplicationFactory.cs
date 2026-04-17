using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace FlexiCore.IntegrationTests;

public class FlexiCoreWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MongoDB:ConnectionString"] = "mongodb://localhost:27017",
                ["MongoDB:DatabaseName"] = "flexicore_test",
                ["Jwt:Secret"] = "TestSecretKey_AtLeast32CharsLong!!",
                ["Jwt:Issuer"] = "FlexiCore",
                ["Jwt:Audience"] = "FlexiCore",
            });
        });
    }
}
