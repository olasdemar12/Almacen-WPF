using Almacen_Sistema.MVVM.Models.Login;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.UpdateUserForm
{
    public partial class UpdateUserInformationFormViewModel
    {
        [ObservableProperty]
        private bool _activeForm = true;

        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatorio")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        [CustomValidation(typeof(UpdateUserInformationFormViewModel), nameof(ValidarErroresExternos))]
        private string _username;

        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatario")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        private string _password;

        [ObservableProperty]
        private UserAccess _accessEnabled;

        [ObservableProperty]
        private bool _isLoading = false;

        private string _errorMessajeValidation = string.Empty;
    }
}
