using FlexiCore.Domain.Entities;

namespace FlexiCore.Application.Interfaces;

public interface IResponseRepository
{
    Task<List<FormResponse>> GetByFormIdAsync(string tenantId, string formId);
    Task<FormResponse?> GetByIdAsync(string tenantId, string responseId);
    Task<FormResponse> CreateAsync(FormResponse response);
}
