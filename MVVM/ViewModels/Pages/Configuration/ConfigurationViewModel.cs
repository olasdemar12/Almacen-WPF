using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Configuration
{
    public partial class ConfigurationViewModel : ObservableObject
    {
        public ConfigurationViewModel(UserAccess access)
        {
            this.AccessEnabled = access;
            _configurationService = new ConfigurationService();
        }

        private readonly IConfigurationService _configurationService;

    }
}
