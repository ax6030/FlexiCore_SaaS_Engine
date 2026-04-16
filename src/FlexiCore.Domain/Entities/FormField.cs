using FlexiCore.Domain.Enums;

namespace FlexiCore.Domain.Entities;

public class FormField
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public FieldType Type { get; set; }
    public bool Required { get; set; }
    public List<string>? Options { get; set; }
    public FieldValidation? Validation { get; set; }
}

public class FieldValidation
{
    public double? Min { get; set; }
    public double? Max { get; set; }
    public int? MaxLength { get; set; }
}
