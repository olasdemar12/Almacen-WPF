using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Pages.AcademicMovements;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views;

public partial class AcademicMovementsView : Page
{
    private bool? _wideLayout;

    public AcademicMovementsView(UserAccess user)
    {
        InitializeComponent();
        DataContext = new AcademicMovementsViewModel(user.IdUser, user.NameUser);
    }

    // Solo presentación: conservar la misma instancia de controles y el DataContext.
    private void Workspace_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (FormColumn is null || GapColumn is null || HistoryColumn is null || HistoryArea is null)
            return;

        // Histéresis: evita oscilaciones de diseño por la barra de desplazamiento.
        bool wide = _wideLayout == true ? e.NewSize.Width >= 940 : e.NewSize.Width >= 980;
        if (_wideLayout == wide) return;
        _wideLayout = wide;

        FormColumn.Width = wide ? new GridLength(340) : new GridLength(1, GridUnitType.Star);
        GapColumn.Width = new GridLength(wide ? 12 : 0);
        HistoryColumn.Width = wide ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        Grid.SetColumn(HistoryArea, wide ? 2 : 0);
        Grid.SetRow(HistoryArea, wide ? 0 : 1);
        HistoryArea.Margin = new Thickness(0, wide ? 0 : 12, 0, 0);
    }
}
