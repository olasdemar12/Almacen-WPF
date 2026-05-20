using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.UpdateUserForm;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.NewUserForm
{
    public partial class NewUserFormViewModel
    {
        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatorio")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        [CustomValidation(typeof(NewUserFormViewModel), nameof(ValidarErroresExternos))]
        private string _userCredential;

        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatorio")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        private string _passwordReal;

        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatorio")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        [CustomValidation(typeof(NewUserFormViewModel), nameof(ValidarErroresExternos))]
        private string _passwordConfirm;

        [ObservableProperty]
        private bool _activeForm = true;

        [ObservableProperty]
        private bool _isLoading;

        private string _errorMessajeValidation = string.Empty;
    }
}
