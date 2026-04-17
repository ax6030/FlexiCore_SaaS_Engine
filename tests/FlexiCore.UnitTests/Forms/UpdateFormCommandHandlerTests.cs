using FlexiCore.Application.Forms.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using FlexiCore.Domain.Enums;
using Moq;

namespace FlexiCore.UnitTests.Forms;

public class UpdateFormCommandHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly UpdateFormCommandHandler _handler;

    public UpdateFormCommandHandlerTests()
    {
        _handler = new UpdateFormCommandHandler(_formRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingForm_UpdatesNameDescriptionFields()
    {
        var original = new FormDefinition
        {
            Id = "form1",
            TenantId = "tenant1",
            Name = "Old Name",
            Description = "Old Desc",
            Fields = []
        };
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(original);
        _formRepoMock.Setup(r => r.UpdateAsync(It.IsAny<FormDefinition>()))
            .ReturnsAsync((FormDefinition f) => f);

        var newFields = new List<FieldDto> { new("email", "Email", FieldType.Email, true, null, null) };
        var command = new UpdateFormCommand("tenant1", "form1", "New Name", "New Desc", newFields);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("New Name", result!.Name);
        Assert.Equal("New Desc", result.Description);
        Assert.Single(result.Fields);
        Assert.Equal("email", result.Fields[0].Key);
    }

    [Fact]
    public async Task Handle_NonExistingForm_ReturnsNull()
    {
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "missing")).ReturnsAsync((FormDefinition?)null);

        var result = await _handler.Handle(
            new UpdateFormCommand("tenant1", "missing", "Name", null, []),
            CancellationToken.None);

        Assert.Null(result);
        _formRepoMock.Verify(r => r.UpdateAsync(It.IsAny<FormDefinition>()), Times.Never);
    }
}
