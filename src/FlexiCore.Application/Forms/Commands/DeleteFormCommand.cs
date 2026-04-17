using FlexiCore.Application.Interfaces;
using MediatR;

namespace FlexiCore.Application.Forms.Commands;

public record DeleteFormCommand(string TenantId, string FormId) : IRequest<bool>;

public class DeleteFormCommandHandler : IRequestHandler<DeleteFormCommand, bool>
{
    private readonly IFormRepository _formRepo;

    public DeleteFormCommandHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public async Task<bool> Handle(DeleteFormCommand request, CancellationToken cancellationToken)
    {
        var form = await _formRepo.GetByIdAsync(request.TenantId, request.FormId);
        if (form is null) return false;

        await _formRepo.DeleteAsync(request.TenantId, request.FormId);
        return true;
    }
}
