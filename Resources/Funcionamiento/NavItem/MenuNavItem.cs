using MaterialDesignThemes.Wpf;
using System;
using System.Windows.Controls;

namespace Almacen_Sistema.Resources.Funcionamiento.NavItem
{
    // Identificadores internos: no dependen del texto, idioma ni orden visual.
    public enum ModuleId
    {
        Home = 1,
        Products = 2,
        Suppliers = 3,
        Inventory = 4,
        Lots = 5,
        Movements = 6,
        Counts = 7,
        Orders = 8,
        Returns = 9,
        Reports = 10,
        Documents = 11,
        Settings = 12
    }

    public sealed class MenuNavItem
    {
        private readonly Func<Page> _createView;

        public ModuleId Id { get; }
        public string Title { get; }
        public string Group { get; }
        public PackIconKind Icon { get; }

        public MenuNavItem(ModuleId id, string title, string group,
            PackIconKind icon, Func<Page> createView)
        {
            Id = id;
            Title = title;
            Group = group;
            Icon = icon;
            _createView = createView ?? throw new ArgumentNullException(nameof(createView));
        }

        // Conserva la política anterior: una vista nueva al cambiar de módulo.
        public Page CreateView() => _createView();
    }
}
