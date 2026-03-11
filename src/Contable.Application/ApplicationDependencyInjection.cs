using Contable.Application.Interfaces;
using Contable.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Contable.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IJournalEntryService, JournalEntryService>();

        return services;
    }
}
