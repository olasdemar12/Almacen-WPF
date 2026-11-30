using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using StockMasterControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.UpdateUserForm
{
    public partial class UpdateUserInformationFormViewModel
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

            if (await _credentialService.ValidateCredentialUser(Username,AccessEnabled.IdUser))
            {
                ClearErrors(nameof(Username));
                _errorMessajeValidation = "Usuario ya existente";
                ValidateProperty(Username,nameof(Username));
                IsLoading = false;
                return;
            }

            AccessEnabled.NameUser = Username;
            AccessEnabled.PasswordUser = Password;
            CloseForm();
            var UpdateTask = _credentialService.UpdateCredentialUserAsync(AccessEnabled);
            var type = UpdateTask.Result.IsSuccess ? NotificationType.Success : NotificationType.Error;
            var NotificationTask = NotificationServiceControl.Instance.ShowNotification(UpdateTask.Result.Message, type);

            await Task.WhenAll(UpdateTask, NotificationTask);
            IsLoading = false;
        }
    }
}
