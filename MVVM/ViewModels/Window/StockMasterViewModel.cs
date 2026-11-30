using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Resources.Funcionamiento.NavItem;
using Almacen_Sistema.UI.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Almacen_Sistema.MVVM.ViewModels.Window
{
    public partial class StockMasterViewModel : ObservableObject
    {
        public ObservableCollection<MenuNavItem> MenuItems { get; set; }

        [ObservableProperty]
        private MenuNavItem _selectedMenuItem;

        [ObservableProperty]
        private string _titlePage;

        [ObservableProperty]
        private object _contentPage;

        private UserAccess userAccess;
        private Action productActon;
        private Action movementAction;
        private Action documentAction;

        public StockMasterViewModel(UserAccess accessEnabled)
        {
            this.userAccess = accessEnabled;
             productActon = new Action(() => OnSelectedMenuItemChanged(MenuItems[1]));
             movementAction = new Action(() => OnSelectedMenuItemChanged(MenuItems[2]));
             documentAction = new Action(() => OnSelectedMenuItemChanged(MenuItems[4]));
            MenuItems = new ObservableCollection<MenuNavItem>
        {
                new MenuNavItem("Inicio",PackIconKind.Home, new InicioView(productActon,movementAction,documentAction)),
                new MenuNavItem("Productos",PackIconKind.PackageVariant,new ProductosView()),
                new MenuNavItem("Movimientos",PackIconKind.SwapHorizontal,  new AcademicMovementsView(accessEnabled)),
                new MenuNavItem("Inventario",PackIconKind.Warehouse,new InvetarioView()),
                new MenuNavItem("Documentos",PackIconKind.FileDocumentOutline,new DocumentosView()),
                new MenuNavItem("Configuración",PackIconKind.Settings,new AcademicSettingsView(accessEnabled)),
                new MenuNavItem("Proveedores",PackIconKind.PackageVariant,new SuppliersView()),
                new MenuNavItem("Lotes",PackIconKind.Warehouse,new LotsView()),
                new MenuNavItem("Conteos",PackIconKind.Warehouse,new CountsView(accessEnabled)),
                new MenuNavItem("Reportes",PackIconKind.FileDocumentOutline,new AcademicReportsView()),
                new MenuNavItem("Pedidos",PackIconKind.PackageVariant,new OrdersView(accessEnabled)),
                new MenuNavItem("Devoluciones",PackIconKind.PackageVariant,new ReturnsView(accessEnabled))
        };


            SelectedMenuItem = MenuItems.FirstOrDefault();
            TitlePage = SelectedMenuItem.Title;
        }

        partial void OnSelectedMenuItemChanged(MenuNavItem value)
        {
            if (value != null)
            {
                TitlePage = value.Title;
                SelectedMenuItem = value;
                switch (TitlePage)
                {
                    case "Inicio":
                        ContentPage = Activator.CreateInstance(typeof(InicioView),this.productActon,this.movementAction,this.documentAction);
                        break;
                    case "Productos":
                        ContentPage = Activator.CreateInstance(typeof(ProductosView));
                        break;
                    case "Movimientos":
                        ContentPage = new AcademicMovementsView(this.userAccess);
                        break;
                    case "Inventario":
                       ContentPage = Activator.CreateInstance(typeof(InvetarioView));
                        break;
                    case "Documentos":
                        ContentPage = Activator.CreateInstance(typeof(DocumentosView));
                        break;
                    case "Configuración":
                        ContentPage = new AcademicSettingsView(this.userAccess);
                        break;
                    case "Proveedores":
                        ContentPage = Activator.CreateInstance(typeof(SuppliersView));
                        break;
                    case "Lotes":
                        ContentPage = Activator.CreateInstance(typeof(LotsView));
                        break;
                    case "Conteos":
                        ContentPage = new CountsView(this.userAccess);
                        break;
                    case "Reportes":
                        ContentPage = new AcademicReportsView();
                        break;
                    case "Pedidos":
                        ContentPage = new OrdersView(this.userAccess);
                        break;
                    case "Devoluciones":
                        ContentPage = new ReturnsView(this.userAccess);
                        break;
                }
            }
        }
        

    }
}
