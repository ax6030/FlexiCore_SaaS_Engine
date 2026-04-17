using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Responses.Queries;

public record GetFormResponsesQuery(string TenantId, string FormId) : IRequest<List<FormResponse>>;

public class GetFormResponsesQueryHandler : IRequestHandler<GetFormResponsesQuery, List<FormResponse>>
{
    private readonly IResponseRepository _responseRepo;

    public GetFormResponsesQueryHandler(IResponseRepository responseRepo) => _responseRepo = responseRepo;

    public Task<List<FormResponse>> Handle(GetFormResponsesQuery request, CancellationToken cancellationToken) =>
        _responseRepo.GetByFormIdAsync(request.TenantId, request.FormId);
}
