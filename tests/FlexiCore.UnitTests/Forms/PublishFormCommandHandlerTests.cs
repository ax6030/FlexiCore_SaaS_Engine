using FlexiCore.Application.Forms.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Forms;

public class PublishFormCommandHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly PublishFormCommandHandler _handler;

    public PublishFormCommandHandlerTests()
    {
        _handler = new PublishFormCommandHandler(_formRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingForm_SetsIsPublishedAndReturns()
    {
        var form = new FormDefinition { Id = "form1", TenantId = "tenant1", IsPublished = false };
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(form);
        _formRepoMock.Setup(r => r.UpdateAsync(It.IsAny<FormDefinition>()))
            .ReturnsAsync((FormDefinition f) => f);

        var result = await _handler.Handle(new PublishFormCommand("tenant1", "form1", true), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result!.IsPublished);
        _formRepoMock.Verify(r => r.UpdateAsync(It.Is<FormDefinition>(f => f.IsPublished == true)), Times.Once);
    }

    [Fact]
    public async Task Handle_ExistingForm_CanUnpublish()
    {
        var form = new FormDefinition { Id = "form1", TenantId = "tenant1", IsPublished = true };
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(form);
        _formRepoMock.Setup(r => r.UpdateAsync(It.IsAny<FormDefinition>()))
            .ReturnsAsync((FormDefinition f) => f);

        var result = await _handler.Handle(new PublishFormCommand("tenant1", "form1", false), CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result!.IsPublished);
    }

    [Fact]
    public async Task Handle_NonExistingForm_ReturnsNull()
    {
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "missing")).ReturnsAsync((FormDefinition?)null);

        var result = await _handler.Handle(new PublishFormCommand("tenant1", "missing", true), CancellationToken.None);

        Assert.Null(result);
        _formRepoMock.Verify(r => r.UpdateAsync(It.IsAny<FormDefinition>()), Times.Never);
    }
}
