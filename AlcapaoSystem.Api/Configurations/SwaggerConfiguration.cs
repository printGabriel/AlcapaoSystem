using Microsoft.OpenApi;
using System.Reflection;

namespace AlcapaoSystem.Api.Configurations
{
    public static class SwaggerConfiguration
    {
        public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Informe o token JWT direto, dessa maneira: {yJhbGc...}",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                options.AddSecurityRequirement(document =>
                {
                    return new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecuritySchemeReference("Bearer", document)
                            ] = []
                    };
                });
            });

            return services;
        }
    }
}
