using Almacen_Sistema.Services.Data.Movements.TransactionHistory;
using Almacen_Sistema.Services.Home;
using Almacen_Sistema.Services.Inventory;
using Almacen_Sistema.Services.Movements.Contracts;
using Almacen_Sistema.Services.Movements.Contracts.Panels;
using Almacen_Sistema.Services.Movements.Implementations;
using Almacen_Sistema.Services.Product.Contracts;
using Almacen_Sistema.Services.Product.Implementations;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Home
{
    public partial class InicioViewModel : ObservableValidator
    {
        public InicioViewModel()
        {
            _homeMovementsService = new TransactionRepository();
            _productService = new ProductService();
            _homeService = new HomeService();
            _inventoryService = new InventoryService();
            _transactionService = new TransactionService();
        }

        IHomeMovementsService _homeMovementsService;
        IProductService _productService;
        IHomeService _homeService;
        IInventoryService _inventoryService;
        ITransactionService _transactionService;
    }
}
