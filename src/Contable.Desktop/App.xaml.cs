using Contable.Desktop.ViewModels;
using Contable.Infrastructure;
using Contable.Application;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using WpfApp = System.Windows.Application;

namespace Contable.Desktop;

public partial class App : WpfApp
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        ConfigureServices();
    }

    private void ConfigureServices()
    {
        var services = new ServiceCollection();

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appDataFolder = Path.Combine(localAppData, "Contable");
        Directory.CreateDirectory(appDataFolder);
        var databasePath = Path.Combine(appDataFolder, "contable.db");

        ApplicationDependencyInjection.AddApplication(services);
        services.AddInfrastructure(databasePath);

        services.AddTransient<AccountViewModel>();
        services.AddTransient<JournalEntryViewModel>();
        services.AddTransient<LedgerViewModel>();

        Services = services.BuildServiceProvider();

        InfrastuctureDependencyInjection.InitializeDatabaseAsync(Services).Wait();
    }
}

