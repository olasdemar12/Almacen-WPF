using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Home
{
    public partial class InicioViewModel
    {
        [RelayCommand]
        public void MoveToProducts()
        {
            MovetoProductsAction?.Invoke();
        }
        [RelayCommand]
        public void MoveToMovements()
        {
            MovetoMovementsAction?.Invoke();
        }
        [RelayCommand]
        public void MoveToDocuments()
        {
            MovetoDocumentsAction?.Invoke();
        }
    }
}
