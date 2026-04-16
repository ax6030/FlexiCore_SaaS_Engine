using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Infrastructure.MongoDB;
using MongoDB.Driver;

namespace FlexiCore.Infrastructure.Repositories;

public class FormRepository : IFormRepository
{
    private readonly MongoDbContext _context;

    public FormRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<List<FormDefinition>> GetAllAsync(string tenantId)
    {
        return await _context.FormDefinitions
            .Find(f => f.TenantId == tenantId)
            .SortByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<FormDefinition?> GetByIdAsync(string tenantId, string formId)
    {
        return await _context.FormDefinitions
            .Find(f => f.TenantId == tenantId && f.Id == formId)
            .FirstOrDefaultAsync();
    }

    public async Task<FormDefinition> CreateAsync(FormDefinition form)
    {
        await _context.FormDefinitions.InsertOneAsync(form);
        return form;
    }

    public async Task<FormDefinition> UpdateAsync(FormDefinition form)
    {
        form.UpdatedAt = DateTime.UtcNow;
        await _context.FormDefinitions.ReplaceOneAsync(
            f => f.TenantId == form.TenantId && f.Id == form.Id, form);
        return form;
    }

    public async Task DeleteAsync(string tenantId, string formId)
    {
        await _context.FormDefinitions.DeleteOneAsync(
            f => f.TenantId == tenantId && f.Id == formId);
    }
}
