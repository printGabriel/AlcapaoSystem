using System.Text;
using AlcapaoSystem.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AlcapaoSystem.Api.Configurations
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure JWT settings
            var section = configuration.GetSection("JwtSettings");

            services.Configure<JwtSettings>(section);

            var jwtSettings = section.Get<JwtSettings>()
                ?? throw new InvalidOperationException(
                    "JwtSettings não configurado.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true, // Verifica se o token foi assinado com a chave correta
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                        ValidateIssuer = true, // Verifica se o emissor do token é válido
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero // Remove o tempo de tolerância para expiração do token
                    };
                });

            services.AddAuthorization();

            return services;
        }
    }
}
