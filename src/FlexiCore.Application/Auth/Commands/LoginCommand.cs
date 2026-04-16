using FlexiCore.Application.Interfaces;
using MediatR;

namespace FlexiCore.Application.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public record LoginResult(bool Success, string? AccessToken = null, string? RefreshToken = null, string? Error = null);

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly ITenantRepository _tenantRepo;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(ITenantRepository tenantRepo, IJwtService jwtService)
    {
        _tenantRepo = tenantRepo;
        _jwtService = jwtService;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepo.GetByEmailAsync(request.Email);
        if (tenant is null || !BCrypt.Net.BCrypt.Verify(request.Password, tenant.PasswordHash))
            return new LoginResult(false, Error: "Invalid credentials.");

        if (!tenant.IsActive)
            return new LoginResult(false, Error: "Account is inactive.");

        var accessToken = _jwtService.GenerateAccessToken(tenant);
        var refreshToken = _jwtService.GenerateRefreshToken();

        tenant.RefreshToken = refreshToken;
        tenant.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _tenantRepo.UpdateAsync(tenant);

        return new LoginResult(true, accessToken, refreshToken);
    }
}
