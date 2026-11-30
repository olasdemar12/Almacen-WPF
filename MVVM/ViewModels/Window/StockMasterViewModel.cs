using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Resources.Funcionamiento.NavItem;
using Almacen_Sistema.UI.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace Almacen_Sistema.MVVM.ViewModels.Window
{
    public partial class StockMasterViewModel : ObservableObject
    {
        public ObservableCollection<MenuNavItem> MenuItems { get; }
        public ICollectionView MenuItemsView { get; }
        public UserAccess CurrentUser { get; }

        [ObservableProperty]
        private MenuNavItem? _selectedMenuItem;

        [ObservableProperty]
        private string _titlePage = string.Empty;

        [ObservableProperty]
        private object? _contentPage;

        [ObservableProperty]
        private bool _isSidebarExpanded = true;

        private ModuleId? _activeModuleId;

        public StockMasterViewModel(UserAccess accessEnabled)
        {
            CurrentUser = accessEnabled ?? throw new ArgumentNullException(nameof(accessEnabled));

            // Se registran fábricas, no instancias anticipadas de las páginas.
            MenuItems = new ObservableCollection<MenuNavItem>
            {
                new(ModuleId.Home, "Inicio", "General", PackIconKind.Home,
                    () => new InicioView(
                        () => NavigateTo(ModuleId.Products),
                        () => NavigateTo(ModuleId.Movements),
                        () => NavigateTo(ModuleId.Documents))),
                new(ModuleId.Products, "Productos", "Catálogos", PackIconKind.PackageVariant,
                    () => new ProductosView()),
                new(ModuleId.Suppliers, "Proveedores", "Catálogos", PackIconKind.TruckDelivery,
                    () => new SuppliersView()),
                new(ModuleId.Inventory, "Inventario", "Almacén", PackIconKind.Warehouse,
                    () => new InvetarioView()),
                new(ModuleId.Lots, "Lotes", "Almacén", PackIconKind.PackageVariantClosed,
                    () => new LotsView()),
                new(ModuleId.Movements, "Movimientos", "Almacén", PackIconKind.SwapHorizontal,
                    () => new AcademicMovementsView(CurrentUser)),
                new(ModuleId.Counts, "Conteos", "Almacén", PackIconKind.PackageCheck,
                    () => new CountsView(CurrentUser)),
                new(ModuleId.Orders, "Pedidos", "Abastecimiento", PackIconKind.ShoppingOutline,
                    () => new OrdersView(CurrentUser)),
                new(ModuleId.Returns, "Devoluciones", "Abastecimiento", PackIconKind.KeyboardReturn,
                    () => new ReturnsView(CurrentUser)),
                new(ModuleId.Reports, "Reportes", "Consultas", PackIconKind.FileDocumentOutline,
                    () => new AcademicReportsView()),
                new(ModuleId.Documents, "Documentos", "Consultas", PackIconKind.FileSign,
                    () => new DocumentosView()),
                new(ModuleId.Settings, "Configuración", "Administración", PackIconKind.Settings,
                    () => new AcademicSettingsView(CurrentUser))
            };

            // La colección original se conserva; la vista agrupada sirve a la UI.
            MenuItemsView = CollectionViewSource.GetDefaultView(MenuItems);
            MenuItemsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(MenuNavItem.Group)));
            NavigateTo(ModuleId.Home);
        }

        [RelayCommand]
        private void ToggleSidebar() => IsSidebarExpanded = !IsSidebarExpanded;

        public void NavigateTo(ModuleId id)
        {
            var target = MenuItems.FirstOrDefault(item => item.Id == id)
                ?? throw new ArgumentOutOfRangeException(nameof(id), id, "Módulo no registrado.");
            SelectedMenuItem = target;
        }

        partial void OnSelectedMenuItemChanged(MenuNavItem? oldValue, MenuNavItem? newValue)
        {
            // Mantener la selección si el control intenta deseleccionar el módulo activo.
            if (newValue is null)
            {
                if (oldValue is not null)
                    SelectedMenuItem = oldValue;
                return;
            }

            if (_activeModuleId == newValue.Id)
                return;

            var page = newValue.CreateView();
            _activeModuleId = newValue.Id;
            TitlePage = newValue.Title;
            ContentPage = page;
        }
    }
}
