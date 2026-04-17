using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Responses.Queries;

public record SearchResponsesQuery(string TenantId, string FormId, string FieldKey, string FieldValue)
    : IRequest<List<FormResponse>>;

public class SearchResponsesQueryHandler : IRequestHandler<SearchResponsesQuery, List<FormResponse>>
{
    private readonly IResponseRepository _responseRepo;

    public SearchResponsesQueryHandler(IResponseRepository responseRepo)
    {
        _responseRepo = responseRepo;
    }

    public Task<List<FormResponse>> Handle(SearchResponsesQuery request, CancellationToken cancellationToken)
        => _responseRepo.SearchAsync(request.TenantId, request.FormId, request.FieldKey, request.FieldValue);
}
