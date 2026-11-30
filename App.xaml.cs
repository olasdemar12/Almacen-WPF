using QuestPDF.Infrastructure;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Almacen_Sistema
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public const int TimeLoad = 200;
        public static int GetTime()
        {
            return TimeLoad;
        }
        protected override void OnStartup(StartupEventArgs e)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            base.OnStartup(e);
        }
    }

}
