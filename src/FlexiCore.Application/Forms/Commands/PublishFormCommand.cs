using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Forms.Commands;

public record PublishFormCommand(string TenantId, string FormId, bool IsPublished) : IRequest<FormDefinition?>;

public class PublishFormCommandHandler : IRequestHandler<PublishFormCommand, FormDefinition?>
{
    private readonly IFormRepository _formRepo;

    public PublishFormCommandHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public async Task<FormDefinition?> Handle(PublishFormCommand request, CancellationToken cancellationToken)
    {
        var form = await _formRepo.GetByIdAsync(request.TenantId, request.FormId);
        if (form is null) return null;

        form.IsPublished = request.IsPublished;
        return await _formRepo.UpdateAsync(form);
    }
}
