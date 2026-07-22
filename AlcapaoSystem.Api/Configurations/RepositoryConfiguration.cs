using AlcapaoSystem.Application.Interfaces.Repositories;
using AlcapaoSystem.Infrastructure.Repositories;

namespace AlcapaoSystem.Api.Configurations;

public static class RepositoryConfiguration
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}