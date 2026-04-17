using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Forms.Queries;

public record GetFormByIdQuery(string TenantId, string FormId) : IRequest<FormDefinition?>;

public class GetFormByIdQueryHandler : IRequestHandler<GetFormByIdQuery, FormDefinition?>
{
    private readonly IFormRepository _formRepo;

    public GetFormByIdQueryHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public Task<FormDefinition?> Handle(GetFormByIdQuery request, CancellationToken cancellationToken) =>
        _formRepo.GetByIdAsync(request.TenantId, request.FormId);
}
