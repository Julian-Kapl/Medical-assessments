using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using MVVMBase;

namespace AvaloniaDesktop.ViewModels
{
    public class ExaminationViewModel: BaseViewModel
    {
        public ExaminationViewModel(WindowController? controller) : base(controller)
        {
        }

        public async Task InitializeDataAsync()
        {
            await Task.CompletedTask;
            // TODO: load data
        }

    }
}
