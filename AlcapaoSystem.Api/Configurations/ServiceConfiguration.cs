using AlcapaoSystem.Application.Interfaces.Services;
using AlcapaoSystem.Application.Services;
using AlcapaoSystem.Infrastructure.Security;
using AlcapaoSystem.Infrastructure.Seed;

namespace AlcapaoSystem.Api.Configurations;

public static class ServiceConfiguration
{
    public static IServiceCollection AddServices(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IPasswordService, PasswordService>();
        
        services.AddScoped<IGameService, GameService>();

        services.AddScoped<DatabaseInitializer>();

        return services;
    }
}