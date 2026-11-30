namespace Almacen_Sistema.MVVM.Models.Orders;

public sealed record OrderSupplier(int Id, string Name, bool Active);
public sealed record OrderProduct(int Id, string Name, string Unit);
public sealed record OrderLot(int Id, string Code, decimal Stock, string? Expiration);
public sealed record OrderDraft(int ProductId, string Product, string Unit, string Destination, decimal Quantity);
public sealed record OrderHeader(long Id, string Folio, string Date, string Supplier, string User, string Notes, string State);
public sealed record OrderLine(long Id, int ProductId, string Product, string Unit, string Destination, decimal Ordered, decimal Received)
{
    public decimal Pending => Math.Max(0, Ordered-Received);
    public decimal Excess => Math.Max(0, Received-Ordered);
}
public sealed record ReceiptDraft(long LineId, int? LotId, string Product, string Destination, string Lot, decimal Quantity, string Notes);
public sealed record ReceiptRow(string Folio, string Date, string Product, string Destination, string Lot, decimal Quantity, string User, string Notes);
