using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Infrastructure.MongoDB;
using MongoDB.Driver;

namespace FlexiCore.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly MongoDbContext _context;

    public TenantRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetByIdAsync(string tenantId)
    {
        return await _context.Tenants
            .Find(t => t.Id == tenantId)
            .FirstOrDefaultAsync();
    }

    public async Task<Tenant?> GetByEmailAsync(string email)
    {
        return await _context.Tenants
            .Find(t => t.Email == email)
            .FirstOrDefaultAsync();
    }

    public async Task<Tenant> CreateAsync(Tenant tenant)
    {
        await _context.Tenants.InsertOneAsync(tenant);
        return tenant;
    }

    public async Task UpdateAsync(Tenant tenant)
    {
        await _context.Tenants.ReplaceOneAsync(t => t.Id == tenant.Id, tenant);
    }
}
