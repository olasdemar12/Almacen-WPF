using Almacen_Sistema.Composition;
using Almacen_Sistema.MVVM.ViewModels.Pages;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Almacen_Sistema.UI.Views
{
    public partial class ProductosView : Page
    {
        public ProductosView()
        {
            InitializeComponent();
            Loaded -= OnLoaded;
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Task.Yield();
            await Task.Delay(App.GetTime());
            var ViewModel = Bootstrapper.CreateProductosViewModel();
            ViewModel.IsBusy = true;
            DataContext = ViewModel;
            await ViewModel.LoadingProducts();
            ViewModel.IsBusy = false;
        }

        // Conserva la condición del SearchBarControl anterior: no buscar texto vacío.
        private void ExecuteProductSearch()
        {
            if (DataContext is ProductViewModel vm && !vm.IsBusy &&
                !string.IsNullOrEmpty(vm.SearchProduct) && vm.SearchProductsCommand.CanExecute(null))
                vm.SearchProductsCommand.Execute(null);
        }

        private void ProductSearch_Click(object sender, RoutedEventArgs e) => ExecuteProductSearch();

        private void ProductSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            ExecuteProductSearch();
        }
    }
}
