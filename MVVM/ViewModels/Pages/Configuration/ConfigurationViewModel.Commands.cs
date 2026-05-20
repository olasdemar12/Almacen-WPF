using Almacen_Sistema.Services.Configuration;
using Almacen_Sistema.UI.Forms.Configuration;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using StockMasterControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Configuration
{
    public partial class ConfigurationViewModel
    {

        [RelayCommand]
        private async Task ManageAccount()
        {
            await DialogHost.Show(new UpdateUserInformationFormView(AccessEnabled), "DialogsRoot");
        }

        [RelayCommand]
        private async Task NewAccount()
        {
            await DialogHost.Show(new NewUserFormView(), "DialogsRoot");
        }

        [RelayCommand]
        private async Task GenereteCSVProducts()
        {
            var resultTask =  _configurationService.SaveDocumentAsync(DocumentCSVModuleGenerate.Productos);
            var type = resultTask.Result.IsSuccess ? NotificationType.Success : NotificationType.Error;
            var NotificationTask = NotificationServiceControl.Instance.ShowNotification(resultTask.Result.Message,type);
            await Task.WhenAll(resultTask, NotificationTask);
            return;
        }

        [RelayCommand]
        private async Task GenereteCSVMovements()
        {
            var resultTask =  _configurationService.SaveDocumentAsync(DocumentCSVModuleGenerate.Movimientos);
            var type = resultTask.Result.IsSuccess ? NotificationType.Success : NotificationType.Error;
            var NotificationTask = NotificationServiceControl.Instance.ShowNotification(resultTask.Result.Message, type);
            await Task.WhenAll(resultTask, NotificationTask);
            return;
        }

        [RelayCommand]
        private async Task GenereteCSVInventory()
        {
            var resultTask =  _configurationService.SaveDocumentAsync(DocumentCSVModuleGenerate.Invetario);
            var type = resultTask.Result.IsSuccess ? NotificationType.Success : NotificationType.Error;
            var NotificationTask = NotificationServiceControl.Instance.ShowNotification(resultTask.Result.Message, type);
            await Task.WhenAll(resultTask, NotificationTask);
            return;
        }
    }
}
