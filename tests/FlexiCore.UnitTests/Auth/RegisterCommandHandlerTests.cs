using FlexiCore.Application.Auth.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Auth;

public class RegisterCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _tenantRepoMock;
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        _tenantRepoMock = new Mock<ITenantRepository>();
        _handler = new RegisterCommandHandler(_tenantRepoMock.Object);
    }

    [Fact]
    public async Task Handle_NewTenant_ReturnsSuccess()
    {
        _tenantRepoMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync((Tenant?)null);
        _tenantRepoMock.Setup(r => r.GetByIdAsync("tenantA")).ReturnsAsync((Tenant?)null);
        _tenantRepoMock.Setup(r => r.CreateAsync(It.IsAny<Tenant>()))
            .ReturnsAsync((Tenant t) => t);

        var command = new RegisterCommand("tenantA", "Company A", "test@example.com", "password123");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        _tenantRepoMock.Verify(r => r.CreateAsync(It.IsAny<Tenant>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ReturnsError()
    {
        _tenantRepoMock.Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(new Tenant { Email = "test@example.com" });

        var command = new RegisterCommand("tenantA", "Company A", "test@example.com", "password123");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("already registered", result.Error);
        _tenantRepoMock.Verify(r => r.CreateAsync(It.IsAny<Tenant>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DuplicateTenantId_ReturnsError()
    {
        _tenantRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((Tenant?)null);
        _tenantRepoMock.Setup(r => r.GetByIdAsync("tenantA"))
            .ReturnsAsync(new Tenant { Id = "tenantA" });

        var command = new RegisterCommand("tenantA", "Company A", "new@example.com", "password123");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("already taken", result.Error);
    }
}
