using System.Windows;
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

    // UI-05: solo reorganiza los controles existentes, sin reconstruir la ficha.
    private void CatalogLayout_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (SupplierEditor is null || ListColumn is null || GapColumn is null || EditorColumn is null || GapRow is null) return;
        bool wide = e.NewSize.Width >= 800;
        int targetColumn = wide ? 2 : 0;
        if (Grid.GetColumn(SupplierEditor) == targetColumn) return;
        ListColumn.Width = new GridLength(1, GridUnitType.Star);
        GapColumn.Width = new GridLength(wide ? 12 : 0);
        EditorColumn.Width = wide ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        GapRow.Height = new GridLength(wide ? 0 : 12);
        Grid.SetColumn(SupplierEditor, targetColumn);
        Grid.SetRow(SupplierEditor, wide ? 0 : 2);
    }
}
