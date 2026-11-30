using System.Windows;
using System.Windows.Controls;
using Almacen_Sistema.MVVM.ViewModels.Pages.Lots;
using Almacen_Sistema.Services.Data.Lots;
using Almacen_Sistema.Services.Lots;

namespace Almacen_Sistema.UI.Views;

public partial class LotsView : Page
{
    private bool? _wideLayout;

    public LotsView()
    {
        InitializeComponent();
        DataContext = new LotsViewModel(new LotService(new LotRepository()));
    }

    private void Workspace_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (ListColumn is null || GapColumn is null || EditorColumn is null || EditorArea is null)
            return;

        // Hysteresis avoids toggling repeatedly when a vertical scrollbar changes the width.
        bool wide = _wideLayout == true ? e.NewSize.Width >= 940 : e.NewSize.Width >= 980;
        if (_wideLayout == wide) return;
        _wideLayout = wide;
        ListColumn.Width = new GridLength(1, GridUnitType.Star);
        GapColumn.Width = new GridLength(wide ? 12 : 0);
        EditorColumn.Width = wide ? new GridLength(320) : new GridLength(0);
        Grid.SetColumn(EditorArea, wide ? 2 : 0);
        Grid.SetRow(EditorArea, wide ? 0 : 1);
        EditorArea.Margin = new Thickness(0, wide ? 0 : 12, 0, 0);
    }
}
