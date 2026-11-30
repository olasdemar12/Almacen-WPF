using Almacen_Sistema.MVVM.Models.Login;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using StockMasterControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.NewUserForm
{
    public partial class NewUserFormViewModel
    {
        [RelayCommand]
        private void CloseForm()
        {
            ActiveForm = false;
            DialogHost.Close("DialogsRoot");
        }

        [RelayCommand]
        private async Task SaveInformationUser()
        {
            IsLoading = true;
            _errorMessajeValidation = string.Empty;
            ValidateAllProperties();
            if (HasErrors)
            {
                SystemSounds.Asterisk.Play();
                IsLoading = false;
                return;
            }

            if (await _credentialService.ValidateCredentialUser(UserCredential))
            {
                ClearErrors(nameof(UserCredential));
                _errorMessajeValidation = "Usuario ya existente.";
                ValidateProperty(UserCredential, nameof(UserCredential));
                IsLoading = false;
                return;
            }

            if(PasswordReal != PasswordConfirm)
            {
                ClearErrors(nameof(PasswordConfirm));
                _errorMessajeValidation = "Las contraseñas no coinciden.";
                ValidateProperty(PasswordConfirm, nameof(PasswordConfirm));
                IsLoading = false;
                return;
            }

            CloseForm();
            var UpdateTask = _credentialService.NewCredentialUserAsync(UserCredential,PasswordConfirm);
            var type = UpdateTask.Result.IsSuccess ? NotificationType.Success : NotificationType.Error;
            var NotificationTask = NotificationServiceControl.Instance.ShowNotification(UpdateTask.Result.Message, type);


            await Task.WhenAll(UpdateTask, NotificationTask);
            IsLoading = false;
        }
    }
}
