using FlexiCore.Application.Forms.Commands;
using FluentValidation;

namespace FlexiCore.Application.Validators;

public class CreateFormValidator : AbstractValidator<CreateFormCommand>
{
    public CreateFormValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.Fields).ChildRules(field =>
        {
            field.RuleFor(f => f.Key)
                .NotEmpty()
                .Matches(@"^[a-z_][a-z0-9_]*$")
                .WithMessage("Field key must be lowercase letters, digits, or underscores.");
            field.RuleFor(f => f.Label).NotEmpty().MaximumLength(100);
        });
    }
}
