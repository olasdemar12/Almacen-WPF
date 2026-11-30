using Almacen_Sistema.MVVM.Models.AcademicMovements;
using Almacen_Sistema.Services.Movements.Academic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.AcademicMovements;

public partial class AcademicMovementsViewModel : ObservableObject
{
    private readonly AcademicMovementService _service = new();
    private readonly int _userId;
    private Guid _operationId = Guid.NewGuid();
    public string UserName { get; }
    public string[] Kinds { get; } = ["Entrada", "Salida", "Piso"];
    public string[] Reasons { get; } = ["Compra", "Abastecimiento a piso", "Merma", "Daño", "Caducidad", "Otro"];
    public string[] HistoryKinds { get; } = ["Todos", "Entrada", "Salida", "Ajuste", "Piso directo", "Devolución"];
    [ObservableProperty] private List<MovementProduct> products = new();
    [ObservableProperty] private List<MovementSupplier> suppliers = new();
    [ObservableProperty] private List<MovementLot> lots = new();
    [ObservableProperty] private MovementProduct? selectedProduct;
    [ObservableProperty] private MovementSupplier? selectedSupplier;
    [ObservableProperty] private MovementLot? selectedLot;
    [ObservableProperty] private string kind = "Entrada";
    [ObservableProperty] private string quantityText = "";
    [ObservableProperty] private string reason = "Compra";
    [ObservableProperty] private string notes = "";
    [ObservableProperty] private string status = "Selecciona un producto para comenzar.";
    [ObservableProperty] private string historySearch = "";
    [ObservableProperty] private string historyKind = "Todos";
    [ObservableProperty] private List<MovementRow> history = new();
    private List<MovementRow> _allHistory = new();
    public bool NeedsSupplier => Kind != "Salida";
    public bool NeedsLot => Kind != "Piso";
    public string Unit => SelectedProduct?.Unit ?? "—";
    public string StockText => !NeedsLot ? "Recepción directa: no cambia el saldo del almacén." : SelectedLot is null ? "Selecciona un lote registrado." : $"Disponible: {SelectedLot.Quantity:0.####} {Unit}";
    public AcademicMovementsViewModel(int userId, string userName)
    { _userId=userId; UserName=userName; Refresh(); }
    partial void OnKindChanged(string value)
    {
        Reason = value == "Salida" ? "Abastecimiento a piso" : "Compra";
        if(!NeedsLot) SelectedLot=null;
        if(!NeedsSupplier) SelectedSupplier=null;
        OnPropertyChanged(nameof(NeedsSupplier)); OnPropertyChanged(nameof(NeedsLot)); OnPropertyChanged(nameof(StockText));
    }
    partial void OnSelectedProductChanged(MovementProduct? value)
    {
        SelectedLot=null; SelectedSupplier=null; Lots=new(); Suppliers=new();
        OnPropertyChanged(nameof(Unit)); OnPropertyChanged(nameof(StockText));
        if(value is null) return;
        try { Lots=_service.Lots(value.IdProduct); Suppliers=_service.Suppliers(value.IdProduct); }
        catch(Exception ex) { Status=ex.Message; }
    }
    partial void OnSelectedLotChanged(MovementLot? value) => OnPropertyChanged(nameof(StockText));
    partial void OnHistorySearchChanged(string value) => FilterHistory();
    partial void OnHistoryKindChanged(string value) => FilterHistory();
    private void FilterHistory()
    {
        var term=HistorySearch.Trim();
        History=_allHistory.Where(r=>(HistoryKind=="Todos" || r.Kind==HistoryKind) && (term.Length==0 || new[]{r.Folio,r.Product,r.Lot,r.Supplier,r.User,r.Reason,r.Date}.Any(s=>s.Contains(term,StringComparison.OrdinalIgnoreCase)))).ToList();
    }
    [RelayCommand] private void Refresh()
    {
        try
        {
            int? id=SelectedProduct?.IdProduct, lot=SelectedLot?.IdLot, supplier=SelectedSupplier?.IdSupplier;
            var next=_service.Products(); SelectedProduct=null; Products=next; SelectedProduct=next.FirstOrDefault(p=>p.IdProduct==id);
            if(NeedsLot) SelectedLot=Lots.FirstOrDefault(l=>l.IdLot==lot);
            if(NeedsSupplier) SelectedSupplier=Suppliers.FirstOrDefault(s=>s.IdSupplier==supplier);
            _allHistory=_service.History(); FilterHistory();
        }
        catch(Exception ex) { Status="No se pudo actualizar: "+ex.Message; }
    }
    [RelayCommand] private void Confirm()
    {
        if(SelectedProduct is null) { Status="Selecciona un producto."; return; }
        if(NeedsLot && SelectedLot is null) { Status="Selecciona un lote."; return; }
        if(NeedsSupplier && SelectedSupplier is null) { Status="Selecciona un proveedor. Asócialo antes en Proveedores."; return; }
        if(!decimal.TryParse(QuantityText,NumberStyles.AllowDecimalPoint,CultureInfo.CurrentCulture,out var qty) && !decimal.TryParse(QuantityText,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out qty)) { Status="Escribe una cantidad válida sin separador de miles."; return; }
        if(qty<=0) { Status="La cantidad debe ser mayor que cero."; return; }
        if(string.IsNullOrWhiteSpace(Reason)) { Status="Indica un motivo."; return; }
        var label=Kind=="Piso"?"Recepción directa al piso":Kind;
        if(MessageBox.Show($"{label}: {qty:0.####} {Unit} de {SelectedProduct.Name}\n{(NeedsLot?SelectedLot!.Code:"No modifica existencias")}\n\n¿Confirmar?","Confirmar operación",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes) return;
        MovementResult result;
        try { result=_service.Register(new(_operationId,_userId,SelectedProduct.IdProduct,NeedsLot?SelectedLot?.IdLot:null,NeedsSupplier?SelectedSupplier?.IdSupplier:null,Kind,qty,Reason,Notes)); }
        catch(Exception ex) { Status="No se confirmó: "+ex.Message; return; }
        QuantityText=""; Notes=""; _operationId=Guid.NewGuid();
        var message=result.After.HasValue?$"Confirmado: {result.Folio} | {result.Before:0.####} → {result.After:0.####}":$"Recepción registrada: {result.Folio}. Saldo sin cambios.";
        Status=message; Refresh();
        if(Status!=message) Status=message+" | "+Status;
    }
}
