using Almacen_Sistema.Services.Security;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Dialogs.Login;

public partial class PasswordRecoveryWindow : System.Windows.Window
{
    private readonly AccountSecurityService _accounts=new();
    private string? _loadedUsername;
    public PasswordRecoveryWindow() => InitializeComponent();
    private void Username_Changed(object sender,TextChangedEventArgs e)
    {
        _loadedUsername=null;
        if(RecoveryFields is null || QuestionText is null || Answer is null || Password is null || Confirmation is null || StatusText is null) return;
        RecoveryFields.IsEnabled=false; QuestionText.Text=""; Answer.Clear(); Password.Clear(); Confirmation.Clear(); StatusText.Text="";
    }
    private void Question_Click(object sender,RoutedEventArgs e)
    {
        try
        {
            _loadedUsername=null; RecoveryFields.IsEnabled=false; QuestionText.Text="";
            var name=Username.Text.Trim(); var question=_accounts.GetQuestion(name);
            if(question is null) { StatusText.Text="No hay recuperación configurada para esos datos."; return; }
            _loadedUsername=name; QuestionText.Text=question; RecoveryFields.IsEnabled=true; StatusText.Text="Responde la pregunta y elige una nueva contraseña.";
        }
        catch(Exception ex) { StatusText.Text="No se pudo consultar: "+ex.Message; }
    }
    private void Reset_Click(object sender,RoutedEventArgs e)
    {
        try
        {
            if(_loadedUsername is null || _loadedUsername!=Username.Text.Trim()) throw new InvalidOperationException("Consulta nuevamente la pregunta.");
            if(Password.Password!=Confirmation.Password) throw new InvalidOperationException("Las contraseñas no coinciden.");
            _accounts.Recover(_loadedUsername,Answer.Password,Password.Password);
            MessageBox.Show(this,"Contraseña restablecida. Inicia sesión con la nueva contraseña.","Stock Master",MessageBoxButton.OK,MessageBoxImage.Information);
            Close();
        }
        catch(Exception ex) { StatusText.Text=ex.Message; Answer.Clear(); }
    }
}
