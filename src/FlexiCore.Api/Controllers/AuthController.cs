using FlexiCore.Application.Auth.Commands;
using FlexiCore.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlexiCore.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITenantRepository _tenantRepo;
    private readonly IJwtService _jwtService;

    public AuthController(IMediator mediator, ITenantRepository tenantRepo, IJwtService jwtService)
    {
        _mediator = mediator;
        _tenantRepo = tenantRepo;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _mediator.Send(
            new RegisterCommand(request.TenantId, request.Name, request.Email, request.Password));

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Ok(new { message = "Registered successfully." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password));

        if (!result.Success)
            return Unauthorized(new { error = result.Error });

        return Ok(new
        {
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var tenant = await _tenantRepo.GetByIdAsync(request.TenantId);
        if (tenant is null
            || tenant.RefreshToken != request.RefreshToken
            || tenant.RefreshTokenExpiry < DateTime.UtcNow)
            return Unauthorized(new { error = "Invalid or expired refresh token." });

        var accessToken = _jwtService.GenerateAccessToken(tenant);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        tenant.RefreshToken = newRefreshToken;
        tenant.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _tenantRepo.UpdateAsync(tenant);

        return Ok(new { accessToken, refreshToken = newRefreshToken });
    }
}

public record RegisterRequest(string TenantId, string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string TenantId, string RefreshToken);
