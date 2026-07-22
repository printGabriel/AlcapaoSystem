using AlcapaoSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AlcapaoSystem.Api.Configurations
{
    public static class DbContextConfiguration
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AlcapaoSystemDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
                        
            return services;
        }
    }
}
