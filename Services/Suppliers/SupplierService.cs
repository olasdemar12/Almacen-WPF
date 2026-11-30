using Almacen_Sistema.MVVM.Models.Suppliers;
using Almacen_Sistema.Services.Data.Suppliers;
using Microsoft.Data.Sqlite;

namespace Almacen_Sistema.Services.Suppliers;

public sealed class SupplierService(ISupplierRepository repository) : ISupplierService
{
    public List<Supplier> GetSuppliers() => repository.GetSuppliers();
    public List<SupplierProduct> GetProducts(int supplierId, bool linked) => repository.GetProducts(supplierId, linked);
    public int Save(Supplier supplier)
    {
        var name = supplier.SupplierName.Trim();
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre del proveedor es obligatorio.");
        if (name.Length > 150) throw new ArgumentException("El nombre admite hasta 150 caracteres.");
        try { return repository.Save(supplier with { SupplierName=name, ContactName=supplier.ContactName.Trim(), Phone=supplier.Phone.Trim(), Notes=supplier.Notes.Trim() }); }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
        { throw new InvalidOperationException("Ya existe un proveedor con ese nombre.", ex); }
    }
    public void Link(int supplierId, int productId)
    {
        try { repository.Link(supplierId, productId); }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        { throw new InvalidOperationException("El producto ya está asociado a este proveedor.", ex); }
    }
    public void Unlink(int supplierId, int productId) => repository.Unlink(supplierId, productId);
}
