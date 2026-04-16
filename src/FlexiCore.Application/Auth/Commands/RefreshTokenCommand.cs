using FlexiCore.Application.Interfaces;
using MediatR;

namespace FlexiCore.Application.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResult>;

public record RefreshTokenResult(bool Success, string? AccessToken = null, string? NewRefreshToken = null, string? Error = null);

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResult>
{
    private readonly ITenantRepository _tenantRepo;
    private readonly IJwtService _jwtService;

    public RefreshTokenCommandHandler(ITenantRepository tenantRepo, IJwtService jwtService)
    {
        _tenantRepo = tenantRepo;
        _jwtService = jwtService;
    }

    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Note: In production, you'd look up tenant by refresh token via a dedicated index
        // For now, this is handled at the API layer by passing tenantId
        await Task.CompletedTask;
        return new RefreshTokenResult(false, Error: "Use the API endpoint which also accepts tenantId.");
    }
}
