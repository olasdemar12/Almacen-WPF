using Almacen_Sistema.MVVM.ViewModels.Pages.Documents;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views
{
    public partial class DocumentosView : Page
    {
        private bool? _wideLayout;

        public DocumentosView()
        {
            InitializeComponent();
            this.Loaded -= OnLoaded;
            this.Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Task.Yield();
            await Task.Delay(App.GetTime());
            var vm = new DocumentsViewModel();
            this.DataContext = vm;
            await vm.LoadingInformationModule();
        }

        // Presentación: no reconstruir ni cambiar el DataContext de las vistas previas.
        private void Workspace_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (FormColumn is null || GapColumn is null || PreviewColumn is null || PreviewArea is null)
                return;
            bool wide = _wideLayout == true ? e.NewSize.Width >= 940 : e.NewSize.Width >= 980;
            if (_wideLayout == wide) return;
            _wideLayout = wide;
            FormColumn.Width = wide ? new GridLength(320) : new GridLength(1, GridUnitType.Star);
            GapColumn.Width = new GridLength(wide ? 12 : 0);
            PreviewColumn.Width = wide ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            Grid.SetColumn(PreviewArea, wide ? 2 : 0);
            Grid.SetRow(PreviewArea, wide ? 0 : 1);
            PreviewArea.Margin = new Thickness(0, wide ? 0 : 12, 0, 0);
        }
    }
}
