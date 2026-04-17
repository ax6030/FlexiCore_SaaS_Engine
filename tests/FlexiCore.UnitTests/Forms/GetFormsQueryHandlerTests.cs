using FlexiCore.Application.Forms.Queries;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Forms;

public class GetFormsQueryHandlerTests
{
    private readonly Mock<IFormRepository> _formRepoMock = new();
    private readonly GetFormsQueryHandler _handler;

    public GetFormsQueryHandlerTests()
    {
        _handler = new GetFormsQueryHandler(_formRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsTenantForms()
    {
        var forms = new List<FormDefinition>
        {
            new() { Id = "f1", TenantId = "tenant1", Name = "Form A" },
            new() { Id = "f2", TenantId = "tenant1", Name = "Form B" },
        };
        _formRepoMock.Setup(r => r.GetAllAsync("tenant1")).ReturnsAsync(forms);

        var result = await _handler.Handle(new GetFormsQuery("tenant1"), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.All(result, f => Assert.Equal("tenant1", f.TenantId));
    }

    [Fact]
    public async Task Handle_NoForms_ReturnsEmptyList()
    {
        _formRepoMock.Setup(r => r.GetAllAsync("tenant1")).ReturnsAsync([]);

        var result = await _handler.Handle(new GetFormsQuery("tenant1"), CancellationToken.None);

        Assert.Empty(result);
    }
}
