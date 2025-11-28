using AnyWareTask.API.Helpers;
using AnyWareTask.Application.Interfaces;
using AnyWareTask.Application.Repositories;
using AnyWareTask.Infrastructure.RedisCacheService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace AnyWareTask.API.Extention
{
    public static class ServiceApplication
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection Services, IConfiguration configuration)
        {

            #region Error Handel 
            Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(p => p.Value?.Errors.Count() > 0)
                                             .SelectMany(p => p.Value?.Errors)
                                             .Select(e => e.ErrorMessage)
                                             .ToArray();
                    var validtionErrorResponse = new ApiCustomResponse<string>(
                        statusCode: 400,
                        message: "Validation Error",
                        success: false,
                        data: null
                    )
                    {
                        Errors = errors
                    };
                    // Force response to be 200 OK:
                    var result = new ObjectResult(validtionErrorResponse)
                    {
                        StatusCode = 400
                    };
                    return result;
                };
            }
           );
            #endregion



            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddScoped<IOrdercache, OrderCache>();



            return Services;
        }
    }
}