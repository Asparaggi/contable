using Contable.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace Contable.Desktop.Views
{
    public partial class AccountsView : UserControl
    {
        public AccountsView()
        {
            InitializeComponent();
            DataContext = App.Services.GetRequiredService<AccountViewModel>();
            
            if (DataContext is AccountViewModel vm)
            {
                _ = vm.LoadAccountsCommand.ExecuteAsync(null);
            }
        }
    }
}
