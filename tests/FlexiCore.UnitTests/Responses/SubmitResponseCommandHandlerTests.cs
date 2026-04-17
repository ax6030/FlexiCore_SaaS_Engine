using FlexiCore.Application.Interfaces;
using FlexiCore.Application.Responses.Commands;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Responses;

public class SubmitResponseCommandHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly Mock<IResponseRepository> _responseRepoMock = new();
    private readonly SubmitResponseCommandHandler _handler;

    public SubmitResponseCommandHandlerTests()
    {
        _handler = new SubmitResponseCommandHandler(_formRepoMock.Object, _responseRepoMock.Object);
    }

    [Fact]
    public async Task Handle_PublishedForm_CreatesAndReturnsResponse()
    {
        var form = new FormDefinition { Id = "form1", TenantId = "tenant1", IsPublished = true };
        var data = new Dictionary<string, object> { { "name", "Alice" } };
        var created = new FormResponse { Id = "resp1", TenantId = "tenant1", FormId = "form1", Data = data };

        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(form);
        _responseRepoMock.Setup(r => r.CreateAsync(It.IsAny<FormResponse>())).ReturnsAsync(created);

        var command = new SubmitResponseCommand("tenant1", "form1", data, "1.2.3.4", "Mozilla/5.0");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("resp1", result!.Id);
        _responseRepoMock.Verify(r => r.CreateAsync(It.Is<FormResponse>(resp =>
            resp.TenantId == "tenant1" &&
            resp.FormId == "form1" &&
            resp.SubmitterInfo.Ip == "1.2.3.4")), Times.Once);
    }

    [Fact]
    public async Task Handle_UnpublishedForm_ReturnsNull()
    {
        var form = new FormDefinition { Id = "form1", TenantId = "tenant1", IsPublished = false };
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "form1")).ReturnsAsync(form);

        var command = new SubmitResponseCommand("tenant1", "form1", [], null, null);
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Null(result);
        _responseRepoMock.Verify(r => r.CreateAsync(It.IsAny<FormResponse>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FormNotFound_ReturnsNull()
    {
        _formRepoMock.Setup(r => r.GetByIdAsync("tenant1", "missing")).ReturnsAsync((FormDefinition?)null);

        var command = new SubmitResponseCommand("tenant1", "missing", [], null, null);
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Null(result);
        _responseRepoMock.Verify(r => r.CreateAsync(It.IsAny<FormResponse>()), Times.Never);
    }
}
