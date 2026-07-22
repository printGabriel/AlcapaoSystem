namespace AlcapaoSystem.Api.Configurations;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddJwtAuthentication(configuration);
        services.AddRepositories();
        services.AddServices();
        services.AddSwaggerConfiguration();

        return services;
    }
}