using Almacen_Sistema.MVVM.Models.Lots;
using Almacen_Sistema.Services.Lots;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Lots;

public partial class LotsViewModel : ObservableObject
{
    private readonly LotService service;
    private List<LotProduct> allProducts = new();
    [ObservableProperty] private List<LotProduct> products = new();
    [ObservableProperty] private LotProduct? selectedProduct;
    [ObservableProperty] private List<Lot> lots = new();
    [ObservableProperty] private string search = "";
    [ObservableProperty] private string lotCode = "";
    [ObservableProperty] private DateTime? expirationDate;
    [ObservableProperty] private string notes = "";
    [ObservableProperty] private string status = "";
    [ObservableProperty] private string summary = "Selecciona un producto.";
    [ObservableProperty] private string alerts = "";
    [ObservableProperty] private string fefo = "";
    [ObservableProperty] private bool canEdit;
    public LotsViewModel(LotService service) { this.service=service; Run(()=>Reload()); }
    private void Run(Action action) { try { action(); } catch(Exception ex) { Status="Error: "+ex.Message; } }
    private void Reload(int? id=null)
    {
        id ??= SelectedProduct?.IdProduct;
        allProducts=service.GetProducts(); ApplySearch(id);
    }
    private void ApplySearch(int? id)
    {
        var term=Search?.Trim()??"";
        Products=allProducts.Where(p=>p.ProductName.Contains(term,StringComparison.OrdinalIgnoreCase)).ToList();
        SelectedProduct=Products.FirstOrDefault(p=>p.IdProduct==id)??Products.FirstOrDefault();
        LoadLots();
    }
    partial void OnSearchChanged(string value) => Run(()=>ApplySearch(SelectedProduct?.IdProduct));
    partial void OnSelectedProductChanged(LotProduct? value) => Run(()=>{ ResetForm(); LoadLots(); });
    private void ResetForm() { LotCode=""; ExpirationDate=null; Notes=""; }
    private void LoadLots()
    {
        Lots=new(); Summary="Selecciona un producto."; Alerts=""; Fefo=""; CanEdit=false;
        if(SelectedProduct is not { } p) return;
        Lots=service.GetLots(p.IdProduct);
        CanEdit=p.Active;
        Summary=$"{p.ProductName} | Existencia: {Lots.Sum(l=>l.Quantity):0.####} ({p.Unit}) | {p.ExpirationPolicy}";
        Alerts=$"Próximos a caducar (7 días): {Lots.Count(l=>l.State=="Próximo a caducar")} | Caducados: {Lots.Count(l=>l.State=="Caducado")} | Con saldo y fecha sin verificar: {Lots.Count(l=>l.Quantity>0 && l.ExpirationDate is null && (l.IsLegacy || p.RequiresExpiration!=false))}";
        var suggested=service.RecommendFefo(Lots);
        Fefo=suggested is null?"FEFO: no hay lotes vigentes con fecha y saldo.":$"FEFO: se recomienda {suggested.LotCode} (vence {suggested.ExpirationText}).";
    }
    [RelayCommand] private void Refresh() => Run(()=>{Reload();Status="Inventario actualizado.";});
    [RelayCommand] private void RequireExpiration() => ChangePolicy(true);
    [RelayCommand] private void NoExpiration() => ChangePolicy(false);
    private void ChangePolicy(bool requires) => Run(()=>{
        var p=SelectedProduct??throw new InvalidOperationException("Selecciona un producto.");
        service.SetPolicy(p.IdProduct,requires); Reload(p.IdProduct); Status="Política de caducidad actualizada.";
    });
    [RelayCommand] private void ClearExpiration() => ExpirationDate=null;
    [RelayCommand] private void CreateLot() => Run(()=>{
        var p=SelectedProduct??throw new InvalidOperationException("Selecciona un producto.");
        service.CreateEmptyLot(p.IdProduct,LotCode,ExpirationDate,Notes); ResetForm(); Reload(p.IdProduct); Status="Lote registrado con saldo cero. La entrada de mercancía se realizará desde Movimientos.";
    });
}
