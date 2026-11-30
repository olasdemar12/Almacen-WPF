using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Lots;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Almacen_Sistema.Services.Data.Lots;

public sealed class LotRepository
{
    public List<LotProduct> GetProducts()
    {
        using var c = DatabaseManager.Instance.CreateConnection(); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT p.IdProduct,p.ProductName,p.TypeSale,p.RequiresExpiration,a.TotalQuantity,p.Active
            FROM Products p JOIN AcademicStockSummary a ON a.IdProduct=p.IdProduct
            ORDER BY p.ProductName;
            """;
        using var r = cmd.ExecuteReader();
        var rows = new List<LotProduct>();
        while (r.Read()) rows.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.IsDBNull(3)?null:r.GetBoolean(3),r.GetDecimal(4),r.GetBoolean(5)));
        return rows;
    }
    public List<Lot> GetLots(int productId, DateTime today, int alertDays)
    {
        using var c = DatabaseManager.Instance.CreateConnection(); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT IdLot,LotCode,ExpirationDate,ReceivedDate,Quantity,IsLegacy,COALESCE(Notes,'')
            FROM Lots WHERE IdProduct=$id
            ORDER BY CASE WHEN ExpirationDate IS NULL THEN 1 ELSE 0 END,ExpirationDate,IdLot;
            """;
        cmd.Parameters.AddWithValue("$id",productId);
        using var r = cmd.ExecuteReader();
        var rows = new List<Lot>();
        while (r.Read())
        {
            DateTime? expiry = ReadDate(r,2); var qty = r.GetDecimal(4); var legacy = r.GetBoolean(5);
            string state = qty == 0 ? "Sin existencias" : expiry is null ? (legacy ? "Migrado: verificar fecha" : "Sin fecha") : expiry.Value.Date < today.Date ? "Caducado" : expiry.Value.Date <= today.Date.AddDays(alertDays) ? "Próximo a caducar" : "Vigente";
            rows.Add(new(r.GetInt32(0),r.GetString(1),expiry,ReadDate(r,3),qty,legacy,r.GetString(6),state));
        }
        return rows;
    }
    private static DateTime? ReadDate(SqliteDataReader r,int i) => r.IsDBNull(i)?null:DateTime.ParseExact(r.GetString(i),"yyyy-MM-dd",CultureInfo.InvariantCulture);
    private static bool? ReadPolicy(SqliteConnection c,SqliteTransaction tx,int productId)
    {
        using var cmd=c.CreateCommand(); cmd.Transaction=tx;
        cmd.CommandText="SELECT RequiresExpiration FROM Products WHERE IdProduct=$id AND Active=1";
        cmd.Parameters.AddWithValue("$id",productId);
        var value=cmd.ExecuteScalar();
        if(value is null) throw new InvalidOperationException("Producto no encontrado o inactivo.");
        return value is DBNull?null:Convert.ToInt32(value)==1;
    }
    public void SetPolicy(int productId,bool requires)
    {
        using var c=DatabaseManager.Instance.CreateConnection(); c.Open(); using var tx=c.BeginTransaction();
        _=ReadPolicy(c,tx,productId);
        using(var check=c.CreateCommand())
        {
            check.Transaction=tx;
            check.CommandText=requires ? "SELECT COUNT(*) FROM Lots WHERE IdProduct=$id AND IsLegacy=0 AND ExpirationDate IS NULL" : "SELECT COUNT(*) FROM Lots WHERE IdProduct=$id AND ExpirationDate IS NOT NULL";
            check.Parameters.AddWithValue("$id",productId);
            if(Convert.ToInt64(check.ExecuteScalar())>0) throw new InvalidOperationException("La política no es compatible con los lotes registrados. No se modificó el producto.");
        }
        using var cmd=c.CreateCommand(); cmd.Transaction=tx;
        cmd.CommandText="UPDATE Products SET RequiresExpiration=$policy WHERE IdProduct=$id";
        cmd.Parameters.AddWithValue("$policy",requires?1:0); cmd.Parameters.AddWithValue("$id",productId);
        cmd.ExecuteNonQuery(); tx.Commit();
    }
    public void CreateEmptyLot(int productId,string code,DateTime? expiry,string notes)
    {
        using var c=DatabaseManager.Instance.CreateConnection(); c.Open(); using var tx=c.BeginTransaction();
        var requires=ReadPolicy(c,tx,productId);
        if(requires is null) throw new InvalidOperationException("Define primero la política de caducidad del producto.");
        if(requires.Value != expiry.HasValue) throw new InvalidOperationException(requires.Value?"La fecha de caducidad es obligatoria.":"Este producto está definido sin caducidad; limpia la fecha.");
        using var cmd=c.CreateCommand(); cmd.Transaction=tx;
        cmd.CommandText="INSERT INTO Lots(IdProduct,LotCode,ExpirationDate,Quantity,OpeningQuantity,IsLegacy,Notes) VALUES($id,$code,$expiry,0,0,0,$notes)";
        cmd.Parameters.AddWithValue("$id",productId); cmd.Parameters.AddWithValue("$code",code);
        cmd.Parameters.AddWithValue("$expiry",expiry.HasValue?(object)expiry.Value.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture):DBNull.Value);
        cmd.Parameters.AddWithValue("$notes",notes);
        cmd.ExecuteNonQuery(); tx.Commit();
    }
}
