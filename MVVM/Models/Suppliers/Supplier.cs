namespace Almacen_Sistema.MVVM.Models.Suppliers;

public sealed record Supplier(int IdSupplier, string SupplierName, string ContactName, string Phone, string Notes, bool Active);
public sealed record SupplierProduct(int IdProduct, string ProductName);
