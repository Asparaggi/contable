using Contable.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace Contable.Desktop.Views
{
    public partial class JournalEntriesView : UserControl
    {
        public JournalEntriesView()
        {
            InitializeComponent();
            DataContext = App.Services.GetRequiredService<JournalEntryViewModel>();
            
            if (DataContext is JournalEntryViewModel vm)
            {
                _ = vm.LoadDataCommand.ExecuteAsync(null);
            }
        }
    }
}
