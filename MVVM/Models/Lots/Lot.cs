namespace Almacen_Sistema.MVVM.Models.Lots;

public sealed record LotProduct(int IdProduct, string ProductName, string Unit, bool? RequiresExpiration, decimal TotalQuantity, bool Active)
{
    public string ExpirationPolicy => RequiresExpiration switch { true => "Requiere caducidad", false => "Sin caducidad", _ => "Por definir" };
    public string DisplayName => Active ? ProductName : ProductName + " (inactivo)";
}

public sealed record Lot(int IdLot, string LotCode, DateTime? ExpirationDate, DateTime? ReceivedDate, decimal Quantity, bool IsLegacy, string Notes, string State)
{
    public string ExpirationText => ExpirationDate?.ToString("dd/MM/yyyy") ?? "Sin fecha";
    public string ReceivedText => ReceivedDate?.ToString("dd/MM/yyyy") ?? "Sin recepción";
}
