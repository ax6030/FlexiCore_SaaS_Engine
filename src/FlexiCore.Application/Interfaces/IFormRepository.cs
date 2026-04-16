using FlexiCore.Domain.Entities;

namespace FlexiCore.Application.Interfaces;

public interface IFormRepository
{
    Task<List<FormDefinition>> GetAllAsync(string tenantId);
    Task<FormDefinition?> GetByIdAsync(string tenantId, string formId);
    Task<FormDefinition> CreateAsync(FormDefinition form);
    Task<FormDefinition> UpdateAsync(FormDefinition form);
    Task DeleteAsync(string tenantId, string formId);
}
