using Almacen_Sistema.MVVM.Models.AcademicMovements;
using Almacen_Sistema.MVVM.Models.Counts;
using Almacen_Sistema.Services.Counts;
using Almacen_Sistema.Services.Movements.Academic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Windows;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Counts;

public partial class CountsViewModel : ObservableObject
{
    private readonly CountService _service=new();
    private readonly AcademicMovementService _catalog=new();
    private readonly int _user;
    private CountSnapshot? _snapshot;
    public string UserName {get;}
    [ObservableProperty] private List<MovementProduct> products=new();
    [ObservableProperty] private List<MovementLot> lots=new();
    [ObservableProperty] private MovementProduct? selectedProduct;
    [ObservableProperty] private MovementLot? selectedLot;
    [ObservableProperty] private string physicalText="";
    [ObservableProperty] private string reason="";
    [ObservableProperty] private string notes="";
    [ObservableProperty] private string status="Selecciona un producto y un lote.";
    [ObservableProperty] private List<CountRow> history=new();
    public CountsViewModel(int user,string name) { _user=user; UserName=name; Refresh(); }
    public string ReferenceText => _snapshot is null?"Sin referencia capturada":$"Saldo de referencia: {_snapshot.Quantity:0.####} {_snapshot.Unit}";
    private bool Parse(out decimal value) => decimal.TryParse(PhysicalText.Trim(),NumberStyles.AllowDecimalPoint,CultureInfo.CurrentCulture,out value) || decimal.TryParse(PhysicalText.Trim(),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out value);
    public string DifferenceText => _snapshot is not null && Parse(out var p) && p>=0 ? $"Diferencia: {p-_snapshot.Quantity:+0.####;-0.####;0} {_snapshot.Unit}" : "Diferencia: —";
    partial void OnPhysicalTextChanged(string value) => OnPropertyChanged(nameof(DifferenceText));
    private void ClearSnapshot() { _snapshot=null; PhysicalText=""; OnPropertyChanged(nameof(ReferenceText)); OnPropertyChanged(nameof(DifferenceText)); }
    partial void OnSelectedProductChanged(MovementProduct? value)
    {
        SelectedLot=null; Lots=new(); ClearSnapshot();
        if(value is not null) try { Lots=_catalog.Lots(value.IdProduct); } catch(Exception ex) { Status=ex.Message; }
    }
    partial void OnSelectedLotChanged(MovementLot? value) { ClearSnapshot(); if(value is not null) Capture(); }
    [RelayCommand] private void Capture()
    {
        ClearSnapshot();
        if(SelectedProduct is null || SelectedLot is null) { Status="Selecciona producto y lote."; return; }
        try { _snapshot=_service.Capture(SelectedProduct.IdProduct,SelectedLot.IdLot); Status="Referencia capturada. Introduce el conteo físico."; OnPropertyChanged(nameof(ReferenceText)); OnPropertyChanged(nameof(DifferenceText)); }
        catch(Exception ex) { Status=ex.Message; }
    }
    [RelayCommand] private void Refresh()
    {
        try { SelectedProduct=null; Products=_catalog.Products(); History=_service.History(); } catch(Exception ex) { Status=ex.Message; }
    }
    [RelayCommand] private void Confirm()
    {
        if(_snapshot is null) { Status="Captura primero el saldo de referencia."; return; }
        if(!Parse(out var p) || p<0) { Status="Introduce una cantidad física válida (puede ser cero)."; return; }
        if(p!=_snapshot.Quantity && string.IsNullOrWhiteSpace(Reason)) { Status="Indica el motivo del ajuste."; return; }
        if(MessageBox.Show($"Referencia: {_snapshot.Quantity:0.####}\nFísico: {p:0.####}\nDiferencia: {p-_snapshot.Quantity:+0.####;-0.####;0}\n\n¿Guardar el conteo?", "Confirmar conteo",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes) return;
        CountResult result;
        try { result=_service.Register(_user,_snapshot,p,Reason,Notes); } catch(Exception ex) { Status="No se guardó: "+ex.Message; return; }
        ClearSnapshot(); Reason=""; Notes="";
        var message=result.Stale?$"Conteo #{result.CountId} guardado para revisión. El saldo cambió; no se aplicó ajuste. Captura una nueva referencia.":result.Folio is null?$"Conteo #{result.CountId} guardado sin diferencia.":$"Ajuste confirmado: {result.Folio} | {result.Before:0.####} → {result.Physical:0.####}";
        Status=message;
        try { History=_service.History(); } catch(Exception ex) { Status=message+" | No se actualizó historial: "+ex.Message; }
    }
}
