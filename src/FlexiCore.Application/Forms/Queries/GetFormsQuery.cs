using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Forms.Queries;

public record GetFormsQuery(string TenantId) : IRequest<List<FormDefinition>>;

public class GetFormsQueryHandler : IRequestHandler<GetFormsQuery, List<FormDefinition>>
{
    private readonly IFormRepository _formRepo;

    public GetFormsQueryHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public Task<List<FormDefinition>> Handle(GetFormsQuery request, CancellationToken cancellationToken) =>
        _formRepo.GetAllAsync(request.TenantId);
}
