using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Domain.Enums;
using MediatR;

namespace FlexiCore.Application.Forms.Commands;

public record FieldValidationDto(double? Min, double? Max, int? MaxLength);
public record FieldDto(string Key, string Label, FieldType Type, bool Required, List<string>? Options, FieldValidationDto? Validation);

public record CreateFormCommand(
    string TenantId,
    string Name,
    string? Description,
    List<FieldDto> Fields) : IRequest<FormDefinition>;

public class CreateFormCommandHandler : IRequestHandler<CreateFormCommand, FormDefinition>
{
    private readonly IFormRepository _formRepo;

    public CreateFormCommandHandler(IFormRepository formRepo) => _formRepo = formRepo;

    public Task<FormDefinition> Handle(CreateFormCommand request, CancellationToken cancellationToken)
    {
        var form = new FormDefinition
        {
            TenantId = request.TenantId,
            Name = request.Name,
            Description = request.Description,
            Fields = MapFields(request.Fields)
        };
        return _formRepo.CreateAsync(form);
    }

    internal static List<FormField> MapFields(List<FieldDto> dtos) =>
        dtos.Select(f => new FormField
        {
            Key = f.Key,
            Label = f.Label,
            Type = f.Type,
            Required = f.Required,
            Options = f.Options,
            Validation = f.Validation is null ? null : new FieldValidation
            {
                Min = f.Validation.Min,
                Max = f.Validation.Max,
                MaxLength = f.Validation.MaxLength
            }
        }).ToList();
}
