using Almacen_Sistema.MVVM.Models.Movements;
using Almacen_Sistema.MVVM.Models.Movements.Inventory;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Home
{
    public partial class InicioViewModel
    {
        [ObservableProperty]
        private int _totalProductsRegisted;
        [ObservableProperty]
        private decimal _valueTotalInventory;
        [ObservableProperty]
        private int _stockLows;
        [ObservableProperty]
        private List<TransactionHistory> _transactionHistoryItems;
        [ObservableProperty]
        List<InventoryRow> _inventoryItems;

        [ObservableProperty]
        private ISeries[] _movementSeries;
        [ObservableProperty]
        private Axis[] _movementXAxes;
        [ObservableProperty]
        private Axis[] _movementYAxes;
        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private Action _movetoProductsAction;
        [ObservableProperty]
        private Action _movetoMovementsAction;
        [ObservableProperty]
        private Action _movetoDocumentsAction;
    }
}
