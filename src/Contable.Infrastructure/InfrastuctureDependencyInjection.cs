using Contable.Application.Interfaces;
using Contable.Infrastructure.Data;
using Contable.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Contable.Infrastructure;

public static class InfrastuctureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databasePath)
    {
        services.AddDbContext<ContableDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IJournalEntryRepository, JournalEntryRepository>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ContableDbContext>();
        await context.Database.EnsureCreatedAsync();
    }
}
