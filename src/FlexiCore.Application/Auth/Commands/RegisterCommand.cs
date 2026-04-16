using FlexiCore.Application.Interfaces;
using FlexiCore.Domain.Entities;
using MediatR;

namespace FlexiCore.Application.Auth.Commands;

public record RegisterCommand(string TenantId, string Name, string Email, string Password) : IRequest<RegisterResult>;

public record RegisterResult(bool Success, string? Error = null);

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResult>
{
    private readonly ITenantRepository _tenantRepo;

    public RegisterCommandHandler(ITenantRepository tenantRepo)
    {
        _tenantRepo = tenantRepo;
    }

    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existing = await _tenantRepo.GetByEmailAsync(request.Email);
        if (existing is not null)
            return new RegisterResult(false, "Email already registered.");

        var existingById = await _tenantRepo.GetByIdAsync(request.TenantId);
        if (existingById is not null)
            return new RegisterResult(false, "Tenant ID already taken.");

        var tenant = new Tenant
        {
            Id = request.TenantId,
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _tenantRepo.CreateAsync(tenant);
        return new RegisterResult(true);
    }
}
