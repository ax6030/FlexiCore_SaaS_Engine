using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Infrastructure.MongoDB;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FlexiCore.Infrastructure.Repositories;

public class ResponseRepository : IResponseRepository
{
    private readonly MongoDbContext _context;

    public ResponseRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<List<FormResponse>> GetByFormIdAsync(string tenantId, string formId)
    {
        return await _context.FormResponses
            .Find(r => r.TenantId == tenantId && r.FormId == formId)
            .SortByDescending(r => r.SubmittedAt)
            .ToListAsync();
    }

    public async Task<FormResponse?> GetByIdAsync(string tenantId, string responseId)
    {
        return await _context.FormResponses
            .Find(r => r.TenantId == tenantId && r.Id == responseId)
            .FirstOrDefaultAsync();
    }

    public async Task<FormResponse> CreateAsync(FormResponse response)
    {
        await _context.FormResponses.InsertOneAsync(response);
        return response;
    }

    public async Task<List<FormResponse>> SearchAsync(string tenantId, string formId, string fieldKey, string fieldValue)
    {
        // Uses the Wildcard Index on data.$** for efficient dynamic field queries
        var filter = new BsonDocument
        {
            { "tenantId", tenantId },
            { "formId", formId },
            { $"data.{fieldKey}", new BsonDocument("$regex", new BsonRegularExpression(fieldValue, "i")) }
        };
        return await _context.FormResponses
            .Find(filter)
            .SortByDescending(r => r.SubmittedAt)
            .ToListAsync();
    }
}
