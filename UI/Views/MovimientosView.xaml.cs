using Almacen_Sistema.Composition;
using Almacen_Sistema.MVVM.ViewModels.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Almacen_Sistema.UI.Views
{
    /// <summary>
    /// Lógica de interacción para MovimientosView.xaml
    /// </summary>
    public partial class MovimientosView : Page
    {
        public MovimientosView()
        {
            InitializeComponent();
            this.Loaded -= OnLoaded;
            this.Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Task.Yield();
            await Task.Delay(App.GetTime());
            var viewModel = Bootstrapper.CreateMovementsViewModel();
            this.DataContext = viewModel;
            await viewModel.LoadMovementDates();
        }
    }
}
