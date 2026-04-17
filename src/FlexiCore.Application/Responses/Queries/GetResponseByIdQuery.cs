using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Responses.Queries;

public record GetResponseByIdQuery(string TenantId, string ResponseId) : IRequest<FormResponse?>;

public class GetResponseByIdQueryHandler : IRequestHandler<GetResponseByIdQuery, FormResponse?>
{
    private readonly IResponseRepository _responseRepo;

    public GetResponseByIdQueryHandler(IResponseRepository responseRepo) => _responseRepo = responseRepo;

    public Task<FormResponse?> Handle(GetResponseByIdQuery request, CancellationToken cancellationToken) =>
        _responseRepo.GetByIdAsync(request.TenantId, request.ResponseId);
}
