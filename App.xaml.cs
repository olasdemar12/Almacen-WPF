using QuestPDF.Infrastructure;
using Almacen_Sistema.Services.Security;
using System.Windows;

namespace Almacen_Sistema;

public partial class App : Application
{
    public const int TimeLoad=200;
    public static int GetTime()=>TimeLoad;
    protected override void OnStartup(StartupEventArgs e)
    {
        QuestPDF.Settings.License=LicenseType.Community;
        try { AccountSecurityService.Initialize(); }
        catch(Exception ex) { MessageBox.Show("No se pudo preparar la seguridad de la base de datos.\n"+ex.Message,"Stock Master",MessageBoxButton.OK,MessageBoxImage.Error); Shutdown(-1); return; }
        base.OnStartup(e);
    }
}
