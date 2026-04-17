using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Forms.Commands;

public record UpdateFormCommand(
    string TenantId,
    string FormId,
    string Name,
    string? Description,
    List<FieldDto> Fields) : IRequest<FormDefinition?>;

public class UpdateFormCommandHandler : IRequestHandler<UpdateFormCommand, FormDefinition?>
{
    private readonly IFormRepository _formRepo;

    public UpdateFormCommandHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public async Task<FormDefinition?> Handle(UpdateFormCommand request, CancellationToken cancellationToken)
    {
        var form = await _formRepo.GetByIdAsync(request.TenantId, request.FormId);
        if (form is null) return null;

        form.Name = request.Name;
        form.Description = request.Description;
        form.Fields = CreateFormCommandHandler.MapFields(request.Fields);

        return await _formRepo.UpdateAsync(form);
    }
}
