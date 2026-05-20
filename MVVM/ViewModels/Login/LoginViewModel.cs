using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Login.Contracts;
using Almacen_Sistema.Services.Login.Implementations;
using Almacen_Sistema.UI.Dialogs.Login;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Media;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Almacen_Sistema.MVVM.ViewModels.Login
{
    public partial class LoginViewModel:ObservableValidator
    {

        //Definicion de Propiedades:
        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatorio")]
        [MinLength(5,ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        private string _username;

        [ObservableProperty]
        [Required(ErrorMessage = "Campo obligatario")]
        [MinLength(5, ErrorMessage = "Mínimo 5 caracteres")]
        [MaxLength(40, ErrorMessage = "Maximo 40 caracteres")]
        private string _passworduser;

        public Action<UserAccess> CloseLogin { get; set; }

        [ObservableProperty]
        private bool _isBusy;

        private IAuthenticationService _authenticationService;


        [RelayCommand]
        private async Task Authentication(object parameter)
        {
            ValidateAllProperties();
            if (HasErrors)
            {
                SystemSounds.Asterisk.Play();
                return;
            }
            IsBusy = true;
            var result = await _authenticationService.CredentialValidation(Username, Passworduser);
            if (result != null)
            {
                CloseLogin?.Invoke(result);
            }
            else
            {
                SystemSounds.Hand.Play();
                IsBusy = false;
                var dialogData = new
                {
                    Titulo = "Usuario o contraseña incorrecto",
                    Mensaje = "Compruebe su usuario y contraseña\npara volver a intentarlo"
                };

                var view = new ErrorLoginDialog
                {
                    DataContext = dialogData
                };
                await DialogHost.Show(view, "RootDialog");
            }
                IsBusy = false;
        }

        public LoginViewModel(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

    }
}
