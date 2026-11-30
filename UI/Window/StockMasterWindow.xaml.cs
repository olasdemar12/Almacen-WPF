using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Window;

namespace Almacen_Sistema.UI.Window
{
    public partial class StockMasterWindow : System.Windows.Window
    {
        public StockMasterWindow(UserAccess accessEnabled)
        {
            InitializeComponent();
            DataContext = new StockMasterViewModel(accessEnabled);
        }
    }
}
