using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MongoDB.Driver;

namespace FlexiCore.IntegrationTests;

[Collection("Integration")]
public class FormApiIntegrationTests : IClassFixture<FlexiCoreWebApplicationFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly FlexiCoreWebApplicationFactory _factory;
    private readonly IMongoDatabase _db;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private const string TenantId = "integtest";
    private const string Email = "int@test.com";
    private const string Password = "IntTest123!";

    public FormApiIntegrationTests(FlexiCoreWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Host = $"{TenantId}.app.test";

        var mongo = new MongoClient("mongodb://localhost:27017");
        _db = mongo.GetDatabase("flexicore_test");
    }

    public async Task InitializeAsync()
    {
        var regResp = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            TenantId,
            Name = "Integration Tenant",
            Email,
            Password
        });
        var regBody = await regResp.Content.ReadAsStringAsync();

        var loginResp = await _client.PostAsJsonAsync("/api/auth/login", new { Email, Password });
        var loginBody = await loginResp.Content.ReadAsStringAsync();

        if (!loginResp.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Login failed {loginResp.StatusCode}. Register: {regResp.StatusCode} {regBody}. Login: {loginBody}");

        var loginJson = JsonDocument.Parse(loginBody).RootElement;
        var token = loginJson.GetProperty("accessToken").GetString();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task DisposeAsync()
    {
        await _db.DropCollectionAsync("form_definitions");
        await _db.DropCollectionAsync("form_responses");
        await _db.DropCollectionAsync("tenants");
    }

    [Fact]
    public async Task CreateForm_Returns201WithFormId()
    {
        var payload = new
        {
            name = "Test Form",
            description = "Integration test form",
            fields = new[]
            {
                new { key = "name", label = "Name", type = "Text", required = true }
            }
        };

        var resp = await _client.PostAsJsonAsync("/api/forms", payload);

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrEmpty(body.GetProperty("id").GetString()));
    }

    [Fact]
    public async Task GetForms_ReturnsCreatedForm()
    {
        // Create a form first
        await _client.PostAsJsonAsync("/api/forms", new
        {
            name = "My Survey",
            fields = Array.Empty<object>()
        });

        var resp = await _client.GetAsync("/api/forms");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var forms = await resp.Content.ReadFromJsonAsync<JsonElement[]>();
        Assert.NotNull(forms);
        Assert.True(forms!.Length >= 1);
    }

    [Fact]
    public async Task PublishForm_ThenSubmit_ReturnsResponse()
    {
        // Create
        var createResp = await _client.PostAsJsonAsync("/api/forms", new
        {
            name = "Publish Test",
            fields = new[] { new { key = "email", label = "Email", type = "Email", required = true } }
        });
        var form = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var formId = form.GetProperty("id").GetString();

        // Publish
        var publishResp = await _client.PostAsync(
            $"/api/forms/{formId}/publish",
            JsonContent.Create(new { isPublished = true }));
        Assert.Equal(HttpStatusCode.OK, publishResp.StatusCode);

        // Submit (public endpoint — no auth header)
        var publicClient = _factory.CreateClient();
        publicClient.DefaultRequestHeaders.Host = $"{TenantId}.app.test";
        var submitResp = await publicClient.PostAsJsonAsync($"/api/public/forms/{formId}/submit", new
        {
            data = new { email = "user@example.com" }
        });

        Assert.Equal(HttpStatusCode.OK, submitResp.StatusCode);
    }

    [Fact]
    public async Task DeleteForm_Returns204()
    {
        var createResp = await _client.PostAsJsonAsync("/api/forms", new
        {
            name = "To Delete",
            fields = Array.Empty<object>()
        });
        var form = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var formId = form.GetProperty("id").GetString();

        var deleteResp = await _client.DeleteAsync($"/api/forms/{formId}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
    }
}
