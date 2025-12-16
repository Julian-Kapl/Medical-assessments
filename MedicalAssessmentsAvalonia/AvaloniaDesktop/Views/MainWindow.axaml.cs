using System.Threading.Tasks;
using Avalonia.Controls;
using AvaloniaDesktop.ViewModels;

namespace AvaloniaDesktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadData();
    }

    private async Task LoadData()
    {
        MainViewModel viewModel = (MainViewModel)DataContext!;
        await viewModel.InitializeDataAsync();
    }
}
