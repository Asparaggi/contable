using Contable.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Contable.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AccountService>();
        services.AddScoped<JournalEntryService>();

        return services;
    }
}
