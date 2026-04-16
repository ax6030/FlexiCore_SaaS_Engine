using FlexiCore.Domain.Entities;

namespace FlexiCore.Application.Interfaces;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(string tenantId);
    Task<Tenant?> GetByEmailAsync(string email);
    Task<Tenant> CreateAsync(Tenant tenant);
    Task UpdateAsync(Tenant tenant);
}
