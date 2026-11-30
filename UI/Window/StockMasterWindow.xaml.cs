using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Window;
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
using System.Windows.Shapes;

namespace Almacen_Sistema.UI.Window
{
    /// <summary>
    /// Lógica de interacción para StockMasterWindow.xaml
    /// </summary>
    public partial class StockMasterWindow : System.Windows.Window
    {
        public StockMasterWindow(UserAccess accessEnabled)
        {
            InitializeComponent();

            var vm = new StockMasterViewModel(accessEnabled);

            this.DataContext = vm;

            // UI-01: apertura temporal de la muestra visual.
            Loaded += (_, _) => new DesignSystemPreviewWindow
            {
                Owner = this
            }.ShowDialog();
        }
    }
}
