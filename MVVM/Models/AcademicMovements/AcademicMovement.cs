namespace Almacen_Sistema.MVVM.Models.AcademicMovements;

public sealed record MovementProduct(int IdProduct, string Name, string Unit);
public sealed record MovementSupplier(int IdSupplier, string Name);
public sealed record MovementLot(int IdLot, string Code, decimal Quantity, string? Expiration, bool IsLegacy)
{
    public string Display => $"{Code} | Saldo: {Quantity:0.####} | Cad.: {Expiration ?? "Sin fecha"}";
}
public sealed record MovementRequest(Guid OperationId, int UserId, int ProductId, int? LotId, int? SupplierId, string Kind, decimal Quantity, string Reason, string Notes);
public sealed record MovementResult(string Folio, decimal? Before, decimal? After);
public sealed record MovementRow(string Date, string Folio, string Kind, string Product, string Lot, decimal Quantity, decimal? Before, decimal? After, string Supplier, string User, string Reason, string Notes);
