using Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.NewUserForm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Almacen_Sistema.UI.Forms.Configuration
{
    /// <summary>
    /// Lógica de interacción para NewUserFormView.xaml
    /// </summary>
    public partial class NewUserFormView : UserControl
    {
        public NewUserFormView()
        {
            InitializeComponent();
            this.DataContext = new NewUserFormViewModel();
        }
    }
}
