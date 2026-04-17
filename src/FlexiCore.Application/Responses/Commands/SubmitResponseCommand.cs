using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Responses.Commands;

public record SubmitResponseCommand(
    string TenantId,
    string FormId,
    Dictionary<string, object> Data,
    string? Ip,
    string? UserAgent) : IRequest<FormResponse?>;

public class SubmitResponseCommandHandler : IRequestHandler<SubmitResponseCommand, FormResponse?>
{
    private readonly IFormRepository _formRepo;
    private readonly IResponseRepository _responseRepo;

    public SubmitResponseCommandHandler(IFormRepository formRepo, IResponseRepository responseRepo)
    {
        _formRepo = formRepo;
        _responseRepo = responseRepo;
    }

    public async Task<FormResponse?> Handle(SubmitResponseCommand request, CancellationToken cancellationToken)
    {
        var form = await _formRepo.GetByIdAsync(request.TenantId, request.FormId);
        if (form is null || !form.IsPublished)
            return null;

        var response = new FormResponse
        {
            TenantId = request.TenantId,
            FormId = request.FormId,
            Data = request.Data,
            SubmitterInfo = new SubmitterInfo
            {
                Ip = request.Ip,
                UserAgent = request.UserAgent
            }
        };

        return await _responseRepo.CreateAsync(response);
    }
}
