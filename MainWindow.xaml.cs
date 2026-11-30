using Almacen_Sistema.Composition;
using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.UI.Window;
using Almacen_Sistema.UI.Dialogs.Login;
using System.Windows;

namespace Almacen_Sistema;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var vm=Bootstrapper.CreateLoginViewModel(); DataContext=vm;
        vm.CloseLogin = new Action<UserAccess>(s=>{
            var stockMaster=new StockMasterWindow(s); stockMaster.Show(); Close();
        });
    }
    private void RecoverPassword_Click(object sender,RoutedEventArgs e)
    {
        var window=new PasswordRecoveryWindow { Owner=this }; window.ShowDialog();
    }
}
