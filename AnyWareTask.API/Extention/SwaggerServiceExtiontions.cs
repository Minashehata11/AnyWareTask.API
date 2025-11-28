

using Microsoft.OpenApi;

namespace AnyWareTask.API.Extention
{
    public static class SwaggerServiceExtinctions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "OrderStoreApi-Task", Version = "v1" });
                var securitySchema = new OpenApiSecurityScheme
                {
                    Description = "Jwt Authorization header",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "bearer"
                 
                };

                
            });
            return services;



        }

    }
}
