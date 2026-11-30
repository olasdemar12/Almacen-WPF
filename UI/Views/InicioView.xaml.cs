using Almacen_Sistema.MVVM.ViewModels.Pages.Home;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views
{
    public partial class InicioView : Page
    {
        private readonly Action _productAction;
        private readonly Action _movementAction;
        private readonly Action _documentAction;
        private bool _loading;

        public InicioView(Action productAction, Action movementAction, Action documentAction)
        {
            _productAction = productAction;
            _movementAction = movementAction;
            _documentAction = documentAction;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            ApplyLayout(DashboardScroll.ActualWidth);
            await LoadDashboardAsync();
        }

        private async void Retry_Click(object sender, RoutedEventArgs e) => await LoadDashboardAsync();

        private async Task LoadDashboardAsync()
        {
            if (_loading) return;
            _loading = true;
            DashboardScroll.Visibility = Visibility.Hidden;
            ErrorOverlay.Visibility = Visibility.Collapsed;
            LoadingOverlay.Visibility = Visibility.Visible;
            try
            {
                var vm = new InicioViewModel
                {
                    MovetoProductsAction = _productAction,
                    MovetoMovementsAction = _movementAction,
                    MovetoDocumentsAction = _documentAction,
                    IsLoading = true
                };
                DataContext = vm;
                await Task.Yield();
                await Task.Delay(App.GetTime());
                await vm.LoadingInformatioModule();
                DashboardScroll.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                // No exponer mensajes técnicos ni mostrar indicadores parciales como datos válidos.
                Debug.WriteLine($"UI-04: error al cargar Inicio ({ex.GetType().Name}).");
                ErrorOverlay.Visibility = Visibility.Visible;
            }
            finally
            {
                if (DataContext is InicioViewModel vm) vm.IsLoading = false;
                LoadingOverlay.Visibility = Visibility.Collapsed;
                _loading = false;
            }
        }

        private void DashboardScroll_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ApplyLayout(e.NewSize.Width);
        }

        // Exclusivamente distribución visual; no vuelve a consultar datos ni navega.
        private void ApplyLayout(double width)
        {
            if (MetricsGrid is null || QuickActionsGrid is null || ActivityGrid is null ||
                ChartCard is null || HistoryCard is null || width <= 0) return;

            // Reservar margen interior y barra de desplazamiento.
            double available = Math.Max(0, width - 52);
            MetricsGrid.Columns = available >= 750 ? 3 : available >= 500 ? 2 : 1;
            QuickActionsGrid.Columns = available >= 920 ? 4 : available >= 460 ? 2 : 1;

            // La tabla tiene varias columnas: solo se comparte la fila en pantallas amplias.
            bool wide = available >= 1260;
            ActivityGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
            ActivityGrid.ColumnDefinitions[1].Width = wide ? new GridLength(1.4, GridUnitType.Star) : new GridLength(0);
            Grid.SetRow(HistoryCard, wide ? 0 : 1);
            Grid.SetColumn(HistoryCard, wide ? 1 : 0);
            ChartCard.Margin = wide ? new Thickness(0, 0, 12, 0) : new Thickness(0, 0, 0, 16);
        }
    }
}
