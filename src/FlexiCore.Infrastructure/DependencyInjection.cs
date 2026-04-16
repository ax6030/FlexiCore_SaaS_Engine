using FlexiCore.Application.Interfaces;
using FlexiCore.Infrastructure.MongoDB;
using FlexiCore.Infrastructure.Repositories;
using FlexiCore.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace FlexiCore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
        var databaseName = config["MongoDB:DatabaseName"] ?? "flexicore";

        services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
        services.AddSingleton(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return new MongoDbContext(client, databaseName);
        });

        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IFormRepository, FormRepository>();
        services.AddScoped<IResponseRepository, ResponseRepository>();
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}
