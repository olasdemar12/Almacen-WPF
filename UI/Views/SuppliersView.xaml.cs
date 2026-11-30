using System.Windows.Controls;
using Almacen_Sistema.MVVM.ViewModels.Pages.Suppliers;
using Almacen_Sistema.Services.Data.Suppliers;
using Almacen_Sistema.Services.Suppliers;

namespace Almacen_Sistema.UI.Views;

public partial class SuppliersView : Page
{
    public SuppliersView()
    {
        InitializeComponent();
        DataContext = new SuppliersViewModel(new SupplierService(new SupplierRepository()));
    }
}
