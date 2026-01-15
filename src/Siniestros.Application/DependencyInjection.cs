using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Siniestros.Application.Siniestros.Commands.CreateSiniestro;

namespace Siniestros.Application;

public static class DependencyInjection
{
       public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<CreateSiniestroHandler>();
        });

        return services;
    }

}
