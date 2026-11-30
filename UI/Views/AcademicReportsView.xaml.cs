using System.Windows.Controls;
using Almacen_Sistema.MVVM.ViewModels.Pages.Reports;

namespace Almacen_Sistema.UI.Views;

public partial class AcademicReportsView : Page
{
    public AcademicReportsView()
    {
        InitializeComponent();
        DataContext=new AcademicReportsViewModel();
    }
}
