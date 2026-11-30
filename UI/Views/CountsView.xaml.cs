using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Pages.Counts;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views;
public partial class CountsView : Page
{
    public CountsView(UserAccess user) { InitializeComponent(); DataContext=new CountsViewModel(user.IdUser,user.NameUser); }
}
