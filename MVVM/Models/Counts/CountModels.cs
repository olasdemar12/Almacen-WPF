namespace Almacen_Sistema.MVVM.Models.Counts;

public sealed record CountSnapshot(int ProductId, int LotId, decimal Quantity, long? LastDetailId, string Unit);
public sealed record CountResult(long CountId, string? Folio, bool Stale, decimal Before, decimal Physical);
public sealed record CountRow(long Id, string Date, string Product, string Lot, decimal Reference, decimal Physical, decimal Difference, string State, string Folio, string User, string Reason, string Notes);
