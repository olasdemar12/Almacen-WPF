using Almacen_Sistema.MVVM.Models.Login;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Configuration
{
    public partial class ConfigurationViewModel
    {
        [ObservableProperty]
        private UserAccess _accessEnabled;
    }
}
