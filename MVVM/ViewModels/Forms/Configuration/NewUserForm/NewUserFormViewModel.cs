using Almacen_Sistema.Services.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.NewUserForm
{
    public partial class NewUserFormViewModel : ObservableValidator
    {
        public NewUserFormViewModel()
        {
            _credentialService = new CredentialService();
        }

        private readonly ICredentialService _credentialService;
    }
}
