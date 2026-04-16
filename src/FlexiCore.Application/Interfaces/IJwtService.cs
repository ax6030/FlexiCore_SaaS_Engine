using FlexiCore.Domain.Entities;

namespace FlexiCore.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(Tenant tenant);
    string GenerateRefreshToken();
}
