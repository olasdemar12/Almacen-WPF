using Almacen_Sistema.MVVM.Models.Movements.Inventory;
using Almacen_Sistema.MVVM.ViewModels.Panels.InventoryInformation;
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

namespace Almacen_Sistema.UI.Panels.Inventory
{
    /// <summary>
    /// Lógica de interacción para InventoryInformationControl.xaml
    /// </summary>
    public partial class InventoryInformationControl : UserControl
    {
        public InventoryInformationControl(InventoryRow? selectionRow)
        {
            InitializeComponent();
            _objectoRowSelection = selectionRow; 
            this.Loaded += OnLoaded;
        }

        private InventoryRow _objectoRowSelection;

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            var vm = new InventoryInformationViewModel(_objectoRowSelection);
            this.DataContext = vm;
            await vm.SetInformationProduct();
        }
    }
}
