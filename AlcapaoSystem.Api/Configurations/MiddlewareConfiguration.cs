using AlcapaoSystem.Api.Middlewares;

namespace AlcapaoSystem.Api.Configurations
{
    public static class MiddlewareConfiguration
    {
        public static IApplicationBuilder UseApplicationMiddlewares(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionMiddleware>();

            return app;
        }
    }
}
