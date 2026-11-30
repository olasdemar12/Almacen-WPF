using System.Windows.Controls;
using Almacen_Sistema.MVVM.ViewModels.Pages.Lots;
using Almacen_Sistema.Services.Data.Lots;
using Almacen_Sistema.Services.Lots;

namespace Almacen_Sistema.UI.Views;

public partial class LotsView : Page
{
    public LotsView()
    {
        InitializeComponent();
        DataContext = new LotsViewModel(new LotService(new LotRepository()));
    }
}
