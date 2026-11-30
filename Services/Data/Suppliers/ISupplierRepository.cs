using Almacen_Sistema.MVVM.Models.Suppliers;

namespace Almacen_Sistema.Services.Data.Suppliers;

public interface ISupplierRepository
{
    List<Supplier> GetSuppliers();
    List<SupplierProduct> GetProducts(int supplierId, bool linked);
    int Save(Supplier supplier);
    void Link(int supplierId, int productId);
    void Unlink(int supplierId, int productId);
}
