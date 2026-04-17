using FlexiCore.Application.Forms.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Forms;

public class DeleteFormCommandHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly DeleteFormCommandHandler _handler;

    public DeleteFormCommandHandlerTests()
    {
        _handler = new DeleteFormCommandHandler(_formRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingForm_DeletesAndReturnsTrue()
    {
        var form = new FormDefinition { Id = "form1", TenantId = "tenant1" };
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(form);
        _formRepoMock.Setup(r => r.DeleteAsync("tenant1", "form1")).Returns(Task.CompletedTask);

        var result = await _handler.Handle(new DeleteFormCommand("tenant1", "form1"), CancellationToken.None);

        Assert.True(result);
        _formRepoMock.Verify(r => r.DeleteAsync("tenant1", "form1"), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingForm_ReturnsFalseWithoutDeleting()
    {
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "missing")).ReturnsAsync((FormDefinition?)null);

        var result = await _handler.Handle(new DeleteFormCommand("tenant1", "missing"), CancellationToken.None);

        Assert.False(result);
        _formRepoMock.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
