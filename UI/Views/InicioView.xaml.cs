using Almacen_Sistema.MVVM.ViewModels.Pages.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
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
    /// Lógica de interacción para InicioView.xaml
    /// </summary>
    public partial class InicioView : Page
    {
        public InicioView(Action productAction, Action movementAction, Action documentAction)
        {
            InitializeComponent();
            this.Loaded -= OnLoaded;
            this.Loaded += OnLoaded;
            this.productActon = productAction;
            this.movementAction = movementAction;
            this.documentAction = documentAction;
        }

        private Action productActon;
        private Action movementAction;
        private Action documentAction;

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Task.Yield();
            await Task.Delay(App.GetTime());
            var vm = new InicioViewModel();
            this.DataContext = vm;
            vm.MovetoProductsAction = productActon;
            vm.MovetoMovementsAction = movementAction;
            vm.MovetoDocumentsAction = documentAction;
            await vm.LoadingInformatioModule();
        }
    }
}
