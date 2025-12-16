using System.Threading.Tasks;
using Avalonia.Controls;
using MVVMBase;

namespace AvaloniaDesktop.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    public MainViewModel(WindowController? controller) : base(controller)
    {
    }

    public async Task InitializeDataAsync()
    {
        await Task.CompletedTask;
    }
    
    private async Task LoadFile()
    {
#pragma warning disable CS0618 // Type or member is obsolete
        var dialog = new OpenFileDialog
#pragma warning restore CS0618 // Type or member is obsolete
        {
            Title = "Select a file",
            AllowMultiple = false // Set to true if you want to allow multiple file selection
        };

        var result = await dialog.ShowAsync(Controller!.Window);
        if (result != null && result.Length > 0)
        {
            var filename = result[0]; 
            // Read the selected file
        }
    }
}
