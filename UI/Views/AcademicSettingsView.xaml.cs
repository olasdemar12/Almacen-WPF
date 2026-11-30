using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Security;
using Almacen_Sistema.Services.Backup;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views;

public partial class AcademicSettingsView : Page
{
    private readonly UserAccess _user;
    private readonly AccountSecurityService _accounts=new();
    private readonly AcademicBackupService _backup=new();
    public AcademicSettingsView(UserAccess user)
    {
        InitializeComponent(); _user=user;
        SessionText.Text="Sesión: "+user.NameUser;
    }
    private void Run(Action action,string success)
    { try { action(); StatusText.Text=success; } catch(Exception ex) { StatusText.Text="No completado: "+ex.Message; } }
    private static void Match(string a,string b)
    { if(a!=b) throw new InvalidOperationException("La confirmación no coincide."); }
    private void Change_Click(object sender,RoutedEventArgs e)
    {
        Run(()=>{ Match(NewPassword.Password,ConfirmPassword.Password); _accounts.ChangePassword(_user.IdUser,CurrentPassword.Password,NewPassword.Password); CurrentPassword.Clear(); NewPassword.Clear(); ConfirmPassword.Clear(); },"Contraseña actualizada.");
    }
    private void Configure_Click(object sender,RoutedEventArgs e)
    {
        Run(()=>{ Match(PasswordProtection.NormalizeAnswer(Answer.Password),PasswordProtection.NormalizeAnswer(ConfirmAnswer.Password)); _accounts.ConfigureRecovery(_user.IdUser,RecoveryCurrent.Password,Question.Text,Answer.Password); RecoveryCurrent.Clear(); Answer.Clear(); ConfirmAnswer.Clear(); },"Pregunta de seguridad configurada.");
    }
    private void Create_Click(object sender,RoutedEventArgs e)
    {
        Run(()=>{ Match(NewUserPassword.Password,NewUserConfirm.Password); _accounts.CreateAccount(NewUser.Text,NewUserPassword.Password); NewUser.Clear(); NewUserPassword.Clear(); NewUserConfirm.Clear(); },"Cuenta creada correctamente.");
    }
    private void Export_Click(object sender,RoutedEventArgs e)
    {
        var dialog=new SaveFileDialog { Filter="Respaldo Stock Master (*.db)|*.db",DefaultExt=".db",AddExtension=true,FileName="StockMaster-respaldo-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".db" };
        if(dialog.ShowDialog()!=true) return;
        Run(()=>_backup.Export(dialog.FileName),"Respaldo generado y validado: "+dialog.FileName);
    }
    private void Restore_Click(object sender,RoutedEventArgs e)
    {
        var dialog=new OpenFileDialog { Filter="Respaldo Stock Master (*.db)|*.db",CheckFileExists=true };
        if(dialog.ShowDialog()!=true) return;
        bool confirmed=false;
        try
        {
            _backup.ValidateBackup(dialog.FileName);
            if(MessageBox.Show("Se sustituirán TODOS los datos actuales, incluidas las cuentas.\nSe generará una copia preventiva y se cerrará Stock Master.\n\n¿Confirmar restauración?","Confirmar restauración",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes) { StatusText.Text="Restauración cancelada."; return; }
            confirmed=true;
            var safety=_backup.Restore(dialog.FileName);
            MessageBox.Show("Restauración completada. Abre Stock Master nuevamente.\nCopia preventiva: "+safety,"Stock Master",MessageBoxButton.OK,MessageBoxImage.Information);
            Application.Current.Shutdown();
        }
        catch(Exception ex)
        {
            StatusText.Text="No se completó la restauración: "+ex.Message;
            if(confirmed)
            {
                MessageBox.Show(StatusText.Text+"\nStock Master se cerrará por seguridad.","Restauración",MessageBoxButton.OK,MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }
    }
}
