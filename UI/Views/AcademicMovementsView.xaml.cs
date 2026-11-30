using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Pages.AcademicMovements;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views;

public partial class AcademicMovementsView : Page
{
    public AcademicMovementsView(UserAccess user)
    {
        InitializeComponent();
        DataContext = new AcademicMovementsViewModel(user.IdUser, user.NameUser);
    }
}
