using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Suppliers;
using Microsoft.Data.Sqlite;

namespace Almacen_Sistema.Services.Data.Suppliers;

public sealed class SupplierRepository : ISupplierRepository
{
    private static SqliteConnection Open()
    {
        var connection = DatabaseManager.Instance.CreateConnection();

        try
        {
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            command.CommandText = "PRAGMA user_version;";

            int version = Convert.ToInt32(command.ExecuteScalar());

            if (version is not (1 or 2 or 3))
            {
                throw new InvalidOperationException(
                    $"Versión de base de datos no compatible: {version}."
                );
            }

            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public List<Supplier> GetSuppliers()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT IdSupplier,SupplierName,coalesce(ContactName,''),coalesce(Phone,''),coalesce(Notes,''),Active FROM Suppliers ORDER BY SupplierName COLLATE NOCASE;";
        using var reader = command.ExecuteReader();
        var result = new List<Supplier>();
        while (reader.Read()) result.Add(new Supplier(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetBoolean(5)));
        return result;
    }

    public List<SupplierProduct> GetProducts(int supplierId, bool linked)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = linked
            ? "SELECT p.IdProduct,p.ProductName FROM Products p JOIN ProductSuppliers s ON s.IdProduct=p.IdProduct WHERE s.IdSupplier=$id ORDER BY p.ProductName;"
            : "SELECT p.IdProduct,p.ProductName FROM Products p WHERE p.Active=1 AND NOT EXISTS (SELECT 1 FROM ProductSuppliers s WHERE s.IdProduct=p.IdProduct AND s.IdSupplier=$id) ORDER BY p.ProductName;";
        command.Parameters.AddWithValue("$id", supplierId);
        using var reader = command.ExecuteReader();
        var result = new List<SupplierProduct>();
        while (reader.Read()) result.Add(new SupplierProduct(reader.GetInt32(0), reader.GetString(1)));
        return result;
    }

    public int Save(Supplier supplier)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = supplier.IdSupplier == 0
            ? "INSERT INTO Suppliers(SupplierName,ContactName,Phone,Notes,Active) VALUES($name,$contact,$phone,$notes,$active); SELECT last_insert_rowid();"
            : "UPDATE Suppliers SET SupplierName=$name,ContactName=$contact,Phone=$phone,Notes=$notes,Active=$active WHERE IdSupplier=$id;";
        command.Parameters.AddWithValue("$name", supplier.SupplierName);
        command.Parameters.AddWithValue("$contact", supplier.ContactName);
        command.Parameters.AddWithValue("$phone", supplier.Phone);
        command.Parameters.AddWithValue("$notes", supplier.Notes);
        command.Parameters.AddWithValue("$active", supplier.Active ? 1 : 0);
        if (supplier.IdSupplier == 0) return Convert.ToInt32(command.ExecuteScalar());
        command.Parameters.AddWithValue("$id", supplier.IdSupplier);
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("El proveedor ya no existe.");
        return supplier.IdSupplier;
    }

    public void Link(int supplierId, int productId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO ProductSuppliers(IdProduct,IdSupplier) SELECT p.IdProduct,s.IdSupplier FROM Products p CROSS JOIN Suppliers s WHERE p.IdProduct=$product AND s.IdSupplier=$supplier AND p.Active=1 AND s.Active=1;";
        command.Parameters.AddWithValue("$product", productId);
        command.Parameters.AddWithValue("$supplier", supplierId);
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("El producto o proveedor no está activo.");
    }

    public void Unlink(int supplierId, int productId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM ProductSuppliers WHERE IdProduct=$product AND IdSupplier=$supplier;";
        command.Parameters.AddWithValue("$product", productId);
        command.Parameters.AddWithValue("$supplier", supplierId);
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("La asociación ya no existe.");
    }
}
