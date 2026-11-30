using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.MVVM.Models.Orders;
using Almacen_Sistema.Services.Orders;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Almacen_Sistema.UI.Views;

public partial class OrdersView : Page
{
    private readonly OrderService _service=new();
    private readonly int _user;
    private readonly ObservableCollection<OrderDraft> _draft=new();
    private readonly ObservableCollection<ReceiptDraft> _receipts=new();
    private Guid _orderToken=Guid.NewGuid(), _receiptToken=Guid.NewGuid();
    private long? _receiptOrder;
    private bool _ready;
    public OrdersView(UserAccess user) {
        _user=user.IdUser; InitializeComponent(); OrderDraftGrid.ItemsSource=_draft; ReceiptDraftGrid.ItemsSource=_receipts; _ready=true;
        Run(LoadAll);
    }
    private void Run(Action action) { try { action(); } catch(Exception e) { StatusText.Text=e.Message; } }
    private static decimal Quantity(string text) {
        if(!decimal.TryParse(text,NumberStyles.AllowDecimalPoint,CultureInfo.CurrentCulture,out var q)&&!decimal.TryParse(text,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out q)) throw new InvalidOperationException("Escribe una cantidad sin separador de miles.");
        if(q<=0||q>100000000m||decimal.Round(q,4)!=q) throw new InvalidOperationException("Cantidad positiva de hasta cuatro decimales."); return q;
    }
    private void LoadAll() {
        int? cs=(CreateSupplier.SelectedItem as OrderSupplier)?.Id, hs=(HistorySupplier.SelectedItem as OrderSupplier)?.Id;
        var suppliers=_service.Suppliers(); var active=suppliers.Where(s=>s.Active).ToList();
        _ready=false; try { CreateSupplier.ItemsSource=active; CreateSupplier.SelectedItem=active.FirstOrDefault(s=>s.Id==cs); HistorySupplier.ItemsSource=suppliers; HistorySupplier.SelectedItem=suppliers.FirstOrDefault(s=>s.Id==hs); } finally { _ready=true; }
        if(_draft.Count==0) LoadProducts(); LoadHistory();
    }
    private void LoadProducts() { CreateProduct.ItemsSource=CreateSupplier.SelectedItem is OrderSupplier s?_service.Products(s.Id):new List<OrderProduct>(); }
    private void CreateSupplierChanged(object sender,SelectionChangedEventArgs e) { if(!_ready)return; Run(LoadProducts); }
    private void AddOrderLine(object sender,RoutedEventArgs e) => Run(()=>{
        if(CreateSupplier.SelectedItem is not OrderSupplier || CreateProduct.SelectedItem is not OrderProduct p || CreateDestination.SelectedItem is not ComboBoxItem dest) throw new InvalidOperationException("Selecciona proveedor, producto y destino.");
        var d=(string)dest.Content; if(_draft.Any(x=>x.ProductId==p.Id&&x.Destination==d)) throw new InvalidOperationException("El producto ya existe para ese destino; quita el renglón si necesitas corregirlo.");
        var q=Quantity(CreateQuantity.Text); if(p.Unit.Equals("Unidad",StringComparison.OrdinalIgnoreCase)&&decimal.Truncate(q)!=q) throw new InvalidOperationException("Cantidad entera requerida.");
        _draft.Add(new(p.Id,p.Name,p.Unit,d,q)); CreateSupplier.IsEnabled=false; CreateQuantity.Clear(); StatusText.Text="Renglón agregado.";
    });
    private void RemoveOrderLine(object sender,RoutedEventArgs e) { if(OrderDraftGrid.SelectedItem is OrderDraft d) _draft.Remove(d); CreateSupplier.IsEnabled=_draft.Count==0; }
    private void SaveOrder(object sender,RoutedEventArgs e) => Run(()=>{
        if(CreateSupplier.SelectedItem is not OrderSupplier s||_draft.Count==0) throw new InvalidOperationException("Selecciona un proveedor y agrega renglones.");
        if(MessageBox.Show("¿Confirmar el pedido? No modificará existencias.","Pedido",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
        var folio=_service.Create(_user,s.Id,_orderToken,_draft.ToList(),OrderNotes.Text); _orderToken=Guid.NewGuid(); _draft.Clear(); CreateSupplier.IsEnabled=true; OrderNotes.Clear(); StatusText.Text="Pedido confirmado: "+folio; LoadHistory();
    });
    private void HistorySupplierChanged(object sender,SelectionChangedEventArgs e) { if(_ready)Run(LoadHistory); }
    private void ClearFilter(object sender,RoutedEventArgs e) { HistorySupplier.SelectedItem=null; Run(LoadHistory); }
    private void RefreshAll(object sender,RoutedEventArgs e) => Run(LoadAll);
    private void LoadHistory() {
        var id=(OrdersGrid.SelectedItem as OrderHeader)?.Id; var rows=_service.History((HistorySupplier.SelectedItem as OrderSupplier)?.Id); OrdersGrid.ItemsSource=rows; OrdersGrid.SelectedItem=rows.FirstOrDefault(x=>x.Id==id);
        LoadOrder();
    }
    private void OrderSelected(object sender,SelectionChangedEventArgs e) { if(_ready)Run(LoadOrder); }
    private void LoadOrder() {
        var order=OrdersGrid.SelectedItem as OrderHeader;
        if(order is null) { LinesGrid.ItemsSource=null; ReceiptsGrid.ItemsSource=null; return; }
        if(_receiptOrder.HasValue&&_receiptOrder!=order.Id) { StatusText.Text="Hay una recepción pendiente de otro pedido. Vuelve a seleccionarlo o quita sus líneas."; }
        LinesGrid.ItemsSource=_service.Lines(order.Id); ReceiptsGrid.ItemsSource=_service.Receipts(order.Id);
    }
    private void LineSelected(object sender,SelectionChangedEventArgs e) { if(!_ready)return; Run(()=>{
        var line=LinesGrid.SelectedItem as OrderLine; ReceiptLot.IsEnabled=line?.Destination=="Almacen"; ReceiptLot.ItemsSource=line?.Destination=="Almacen"?_service.Lots(line.ProductId):new List<OrderLot>(); ReceiptLot.SelectedItem=null;
    }); }
    private void AddReceiptLine(object sender,RoutedEventArgs e) => Run(()=>{
        if(OrdersGrid.SelectedItem is not OrderHeader o||LinesGrid.SelectedItem is not OrderLine l) throw new InvalidOperationException("Selecciona un pedido y un renglón.");
        if(_receiptOrder.HasValue&&_receiptOrder!=o.Id) throw new InvalidOperationException("Termina o retira la recepción del otro pedido.");
        var lot=ReceiptLot.SelectedItem as OrderLot; if(l.Destination=="Almacen"&&lot is null) throw new InvalidOperationException("Selecciona un lote apto. Si no existe, créalo en Lotes.");
        if(l.Destination=="Piso")lot=null;
        if(_receipts.Any(x=>x.LineId==l.Id&&x.LotId==lot?.Id)) throw new InvalidOperationException("Renglón y lote ya agregados; quita la línea para corregirla.");
        var q=Quantity(ReceiptQuantity.Text); if(l.Unit.Equals("Unidad",StringComparison.OrdinalIgnoreCase)&&decimal.Truncate(q)!=q) throw new InvalidOperationException("Cantidad entera requerida.");
        if(q>Math.Max(0,l.Pending-_receipts.Where(x=>x.LineId==l.Id).Sum(x=>x.Quantity))&&string.IsNullOrWhiteSpace(ReceiptLineNotes.Text)) throw new InvalidOperationException("Documenta el excedente en la observación.");
        _receiptOrder=o.Id; _receipts.Add(new(l.Id,lot?.Id,l.Product,l.Destination,lot?.Code??"No aplica",q,ReceiptLineNotes.Text)); ReceiptQuantity.Clear(); ReceiptLineNotes.Clear(); StatusText.Text="Línea agregada a la recepción.";
    });
    private void RemoveReceiptLine(object sender,RoutedEventArgs e) { if(ReceiptDraftGrid.SelectedItem is ReceiptDraft r)_receipts.Remove(r); if(_receipts.Count==0)_receiptOrder=null; }
    private void SaveReceipt(object sender,RoutedEventArgs e) => Run(()=>{
        if(OrdersGrid.SelectedItem is not OrderHeader o||_receiptOrder!=o.Id||_receipts.Count==0) throw new InvalidOperationException("Selecciona el pedido correspondiente y agrega las líneas recibidas.");
        if(MessageBox.Show("¿Confirmar toda la recepción? Solo las líneas de almacén incrementarán existencias.","Recepción",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
        var folio=_service.Receive(_user,o.Id,_receiptToken,_receipts.ToList(),ReceiptNotes.Text); _receiptToken=Guid.NewGuid(); _receipts.Clear(); _receiptOrder=null; ReceiptNotes.Clear(); StatusText.Text="Recepción confirmada: "+folio; LoadHistory();
    });
}
