using FlexiCore.Domain.Entities;

namespace FlexiCore.Application.Interfaces;

public interface IResponseRepository
{
    Task<List<FormResponse>> GetByFormIdAsync(string tenantId, string formId);
    Task<FormResponse?> GetByIdAsync(string tenantId, string responseId);
    Task<FormResponse> CreateAsync(FormResponse response);
    Task<List<FormResponse>> SearchAsync(string tenantId, string formId, string fieldKey, string fieldValue);
}
