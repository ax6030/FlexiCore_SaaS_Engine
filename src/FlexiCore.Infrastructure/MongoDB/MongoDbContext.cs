using FlexiCore.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FlexiCore.Infrastructure.MongoDB;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoClient client, string databaseName)
    {
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Tenant> Tenants =>
        _database.GetCollection<Tenant>("tenants");

    public IMongoCollection<FormDefinition> FormDefinitions =>
        _database.GetCollection<FormDefinition>("form_definitions");

    public IMongoCollection<FormResponse> FormResponses =>
        _database.GetCollection<FormResponse>("form_responses");

    public async Task EnsureIndexesAsync()
    {
        // form_definitions: tenantId + isPublished
        var formDefIndex = Builders<FormDefinition>.IndexKeys
            .Ascending(f => f.TenantId)
            .Ascending(f => f.IsPublished);
        await FormDefinitions.Indexes.CreateOneAsync(
            new CreateIndexModel<FormDefinition>(formDefIndex));

        // form_responses: tenantId + formId + submittedAt
        var responseIndex = Builders<FormResponse>.IndexKeys
            .Ascending(r => r.TenantId)
            .Ascending(r => r.FormId)
            .Descending(r => r.SubmittedAt);
        await FormResponses.Indexes.CreateOneAsync(
            new CreateIndexModel<FormResponse>(responseIndex));

        // Wildcard Index: tenantId + formId + data.$** (dynamic field queries)
        var wildcardKey = new BsonDocument
        {
            { "tenantId", 1 },
            { "formId", 1 },
            { "data.$**", 1 }
        };
        await FormResponses.Indexes.CreateOneAsync(
            new CreateIndexModel<FormResponse>(wildcardKey));

        // tenants: email (unique)
        var tenantEmailIndex = Builders<Tenant>.IndexKeys.Ascending(t => t.Email);
        await Tenants.Indexes.CreateOneAsync(
            new CreateIndexModel<Tenant>(tenantEmailIndex,
                new CreateIndexOptions { Unique = true }));
    }
}
