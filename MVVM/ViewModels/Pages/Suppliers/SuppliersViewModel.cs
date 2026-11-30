using Almacen_Sistema.MVVM.Models.Suppliers;
using Almacen_Sistema.Services.Suppliers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Suppliers;

public partial class SuppliersViewModel : ObservableObject
{
    private readonly ISupplierService service;
    private List<Supplier> all = new();
    [ObservableProperty] private List<Supplier> suppliers = new();
    [ObservableProperty] private List<SupplierProduct> availableProducts = new();
    [ObservableProperty] private List<SupplierProduct> linkedProducts = new();
    [ObservableProperty] private Supplier? selectedSupplier;
    [ObservableProperty] private SupplierProduct? selectedAvailableProduct;
    [ObservableProperty] private SupplierProduct? selectedLinkedProduct;
    [ObservableProperty] private string search = "";
    [ObservableProperty] private string supplierName = "";
    [ObservableProperty] private string contactName = "";
    [ObservableProperty] private string phone = "";
    [ObservableProperty] private string notes = "";
    [ObservableProperty] private bool active = true;
    [ObservableProperty] private string status = "";
    private int editingId;

    public SuppliersViewModel(ISupplierService service)
    {
        this.service = service;
        Run(() => Reload());
    }
    private void Run(Action action)
    {
        try { action(); }
        catch (Exception ex) { Status = "Error: " + ex.Message; }
    }
    private void Reload(int id=0)
    {
        all = service.GetSuppliers();
        ApplyFilter();
        SelectedSupplier = Suppliers.FirstOrDefault(x=>x.IdSupplier==id);
        if (SelectedSupplier is null) ResetEditor();
        else LoadEditor(SelectedSupplier);
    }
    private void ApplyFilter()
    {
        var term = Search?.Trim() ?? "";
        Suppliers = all.Where(x=>x.SupplierName.Contains(term,StringComparison.OrdinalIgnoreCase) || x.ContactName.Contains(term,StringComparison.OrdinalIgnoreCase) || x.Phone.Contains(term,StringComparison.OrdinalIgnoreCase)).ToList();
    }
    partial void OnSearchChanged(string value) => ApplyFilter();
    partial void OnSelectedSupplierChanged(Supplier? value) => Run(() => { if(value is null) ResetEditor(); else LoadEditor(value); });
    private void LoadEditor(Supplier value)
    {
        editingId=value.IdSupplier; SupplierName=value.SupplierName; ContactName=value.ContactName;
        Phone=value.Phone; Notes=value.Notes; Active=value.Active;
        ReloadProducts();
    }
    private void ResetEditor()
    {
        editingId=0; SupplierName=""; ContactName=""; Phone=""; Notes=""; Active=true;
        AvailableProducts=new(); LinkedProducts=new(); SelectedAvailableProduct=null; SelectedLinkedProduct=null;
    }
    private void ReloadProducts()
    {
        SelectedAvailableProduct=null; SelectedLinkedProduct=null;
        AvailableProducts=service.GetProducts(editingId,false);
        LinkedProducts=service.GetProducts(editingId,true);
    }
    [RelayCommand] private void NewSupplier() { SelectedSupplier=null; ResetEditor(); Status="Nuevo proveedor."; }
    [RelayCommand] private void Refresh() => Run(() => { Reload(editingId); Status="Catálogo actualizado."; });
    [RelayCommand] private void Save() => Run(() => {
        int id=service.Save(new Supplier(editingId,SupplierName??"",ContactName??"",Phone??"",Notes??"",Active));
        Search=""; Reload(id); Status="Proveedor guardado correctamente.";
    });
    [RelayCommand] private void Link() => Run(() => {
        if(editingId==0 || SelectedAvailableProduct is null) throw new InvalidOperationException("Guarda o selecciona un proveedor y elige un producto.");
        service.Link(editingId,SelectedAvailableProduct.IdProduct); ReloadProducts(); Status="Producto asociado correctamente.";
    });
    [RelayCommand] private void Unlink() => Run(() => {
        if(editingId==0 || SelectedLinkedProduct is null) throw new InvalidOperationException("Selecciona un producto asociado.");
        service.Unlink(editingId,SelectedLinkedProduct.IdProduct); ReloadProducts(); Status="Asociación retirada. El producto y su historial se conservan.";
    });
}
