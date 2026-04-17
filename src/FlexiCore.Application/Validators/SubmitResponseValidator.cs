using FlexiCore.Application.Responses.Commands;
using FluentValidation;

namespace FlexiCore.Application.Validators;

public class SubmitResponseValidator : AbstractValidator<SubmitResponseCommand>
{
    public SubmitResponseValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.FormId).NotEmpty();
        RuleFor(x => x.Data).NotNull();
    }
}
