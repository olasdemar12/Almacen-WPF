using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.UpdateUserForm
{
    public partial class UpdateUserInformationFormViewModel : ObservableValidator
    {
        public UpdateUserInformationFormViewModel(UserAccess enabled)
        {
            AccessEnabled = enabled;
            this.Username = enabled.NameUser;
            this.Password = enabled.PasswordUser;
            _credentialService = new CredentialService();
        }

        private readonly ICredentialService _credentialService;


    }
}
