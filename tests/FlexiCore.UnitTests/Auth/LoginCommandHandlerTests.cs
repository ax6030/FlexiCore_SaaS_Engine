using FlexiCore.Application.Auth.Commands;
using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _tenantRepoMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _tenantRepoMock = new Mock<ITenantRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _handler = new LoginCommandHandler(_tenantRepoMock.Object, _jwtServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsTokens()
    {
        var tenant = new Tenant
        {
            Id = "tenantA",
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            IsActive = true
        };
        _tenantRepoMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(tenant);
        _jwtServiceMock.Setup(j => j.GenerateAccessToken(tenant)).Returns("access_token");
        _jwtServiceMock.Setup(j => j.GenerateRefreshToken()).Returns("refresh_token");

        var command = new LoginCommand("test@example.com", "password123");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("access_token", result.AccessToken);
        Assert.Equal("refresh_token", result.RefreshToken);
    }

    [Fact]
    public async Task Handle_WrongPassword_ReturnsError()
    {
        var tenant = new Tenant
        {
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            IsActive = true
        };
        _tenantRepoMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(tenant);

        var command = new LoginCommand("test@example.com", "wrongpassword");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("Invalid credentials", result.Error);
    }

    [Fact]
    public async Task Handle_NonExistentEmail_ReturnsError()
    {
        _tenantRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((Tenant?)null);

        var command = new LoginCommand("notexist@example.com", "password123");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.Success);
    }
}
