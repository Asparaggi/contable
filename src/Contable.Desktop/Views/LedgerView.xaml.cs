using Contable.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace Contable.Desktop.Views
{
    public partial class LedgerView : UserControl
    {
        public LedgerView()
        {
            InitializeComponent();
            DataContext = App.Services.GetRequiredService<LedgerViewModel>();
            
            if (DataContext is LedgerViewModel vm)
            {
                _ = vm.LoadAccountsCommand.ExecuteAsync(null);
            }
        }
    }
}
