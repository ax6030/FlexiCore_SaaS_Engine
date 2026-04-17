using FlexiCore.Application.Forms.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Domain.Enums;
using Moq;

namespace FlexiCore.UnitTests.Forms;

public class CreateFormCommandHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly CreateFormCommandHandler _handler;

    public CreateFormCommandHandlerTests()
    {
        _handler = new CreateFormCommandHandler(_formRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesAndReturnsForm()
    {
        var fields = new List<FieldDto>
        {
            new("name", "Name", FieldType.Text, true, null, null)
        };
        var command = new CreateFormCommand("tenant1", "Survey", "Desc", fields);
        var created = new FormDefinition { Id = "form1", TenantId = "tenant1", Name = "Survey" };

        _formRepoMock.Setup(r => r.CreateAsync(It.IsAny<FormDefinition>())).ReturnsAsync(created);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("form1", result.Id);
        Assert.Equal("tenant1", result.TenantId);
        _formRepoMock.Verify(r => r.CreateAsync(It.Is<FormDefinition>(f =>
            f.TenantId == "tenant1" && f.Name == "Survey" && f.Fields.Count == 1)), Times.Once);
    }

    [Fact]
    public async Task Handle_WithValidation_MapsFieldsCorrectly()
    {
        var validation = new FieldValidationDto(1.0, 100.0, 50);
        var fields = new List<FieldDto>
        {
            new("age", "Age", FieldType.Number, true, null, validation)
        };
        var command = new CreateFormCommand("t1", "Form", null, fields);
        _formRepoMock.Setup(r => r.CreateAsync(It.IsAny<FormDefinition>()))
            .ReturnsAsync((FormDefinition f) => f);

        var result = await _handler.Handle(command, CancellationToken.None);

        var field = result.Fields[0];
        Assert.Equal("age", field.Key);
        Assert.Equal(1.0, field.Validation!.Min);
        Assert.Equal(100.0, field.Validation.Max);
        Assert.Equal(50, field.Validation.MaxLength);
    }

    [Fact]
    public async Task Handle_WithOptions_MapsOptionsCorrectly()
    {
        var options = new List<string> { "A", "B", "C" };
        var fields = new List<FieldDto>
        {
            new("choice", "Choice", FieldType.Select, true, options, null)
        };
        var command = new CreateFormCommand("t1", "Form", null, fields);
        _formRepoMock.Setup(r => r.CreateAsync(It.IsAny<FormDefinition>()))
            .ReturnsAsync((FormDefinition f) => f);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(3, result.Fields[0].Options!.Count);
    }
}
