using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Counts;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Almacen_Sistema.Services.Counts;

public sealed class CountService
{
    private static SqliteConnection Open()
    {
        var c = DatabaseManager.Instance.CreateConnection();
        try { c.Open(); using var cmd=c.CreateCommand(); cmd.CommandText="PRAGMA foreign_keys=ON;"; cmd.ExecuteNonQuery(); return c; }
        catch { c.Dispose(); throw; }
    }
    private static SqliteCommand Cmd(SqliteConnection c, SqliteTransaction? tx, string sql, params (string Name, object? Value)[] args)
    {
        var cmd=c.CreateCommand(); cmd.Transaction=tx; cmd.CommandText=sql;
        foreach(var (name,value) in args) cmd.Parameters.AddWithValue(name,value??DBNull.Value);
        return cmd;
    }
    private static int Exec(SqliteConnection c, SqliteTransaction tx, string sql, params (string,object?)[] args)
    { using var cmd=Cmd(c,tx,sql,args); return cmd.ExecuteNonQuery(); }
    private static object? Scalar(SqliteConnection c, SqliteTransaction tx, string sql, params (string,object?)[] args)
    { using var cmd=Cmd(c,tx,sql,args); return cmd.ExecuteScalar(); }
    private static long Insert(SqliteConnection c, SqliteTransaction tx, string sql, params (string,object?)[] args)
    { Exec(c,tx,sql,args); return Convert.ToInt64(Scalar(c,tx,"SELECT last_insert_rowid();")); }
    private static CountSnapshot ReadSnapshot(SqliteConnection c, SqliteTransaction? tx, int product, int lot)
    {
        using var cmd=Cmd(c,tx,"""
            SELECT l.Quantity,(SELECT MAX(d.IdMovementDetail) FROM MovementDetails d WHERE d.IdLot=l.IdLot),p.TypeSale
            FROM Lots l JOIN Products p ON p.IdProduct=l.IdProduct
            WHERE l.IdLot=$l AND l.IdProduct=$p AND p.Active=1;
            """,("$l",lot),("$p",product));
        using var r=cmd.ExecuteReader();
        if(!r.Read()) throw new InvalidOperationException("El lote no existe, no corresponde al producto o el producto está inactivo.");
        return new(product,lot,r.GetDecimal(0),r.IsDBNull(1)?null:r.GetInt64(1),r.GetString(2));
    }
    public CountSnapshot Capture(int product,int lot)
    { using var c=Open(); return ReadSnapshot(c,null,product,lot); }
    public CountResult Register(int user, CountSnapshot snapshot, decimal physical, string reason, string notes)
    {
        if(user<=0 || physical<0 || physical>100000000m || decimal.Round(physical,4)!=physical)
            throw new InvalidOperationException("Cantidad de 0 a 100 millones, con máximo cuatro decimales.");
        reason=reason.Trim(); notes=notes.Trim();
        if(notes.StartsWith("[REFERENCIA DESACTUALIZADA]",StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("El prefijo de estado está reservado para el sistema.");
        var difference=physical-snapshot.Quantity;
        if(difference!=0 && string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("Indica el motivo de la diferencia.");
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM UserAccess WHERE IdUserAccess=$u;",("$u",user)))!=1) throw new InvalidOperationException("Usuario de sesión inexistente.");
        var current=ReadSnapshot(c,tx,snapshot.ProductId,snapshot.LotId);
        if(current.Unit.Equals("Unidad",StringComparison.OrdinalIgnoreCase) && decimal.Truncate(physical)!=physical) throw new InvalidOperationException("El producto por unidad requiere cantidad entera.");
        bool stale=current.Quantity!=snapshot.Quantity || current.LastDetailId!=snapshot.LastDetailId || current.Unit!=snapshot.Unit;
        var now=DateTime.Now;
        var count=Insert(c,tx,"INSERT INTO Counts(IdUserAccess,RegisterDate,Notes) VALUES($u,$d,$n);",("$u",user),("$d",now.ToString("yyyy-MM-dd HH:mm:ss.fffffff",CultureInfo.InvariantCulture)),("$n",stale?"[REFERENCIA DESACTUALIZADA] "+notes:notes));
        long? movement=null; string? folio=null;
        if(!stale && difference!=0)
        {
            if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",snapshot.ProductId)))!=0) throw new InvalidOperationException("Existencias desincronizadas. No se aplicó el ajuste.");
            folio="AJU-"+Guid.NewGuid().ToString("N");
            movement=Insert(c,tx,"INSERT INTO TransactionHistory(IdProduct,TypeMovement,Quantity,RegisterDate,Notes,Confirmed,Folio,IdUserAccess,Reason) VALUES($p,'Ajuste',$q,$d,$n,1,$f,$u,$r);",("$p",snapshot.ProductId),("$q",(double)Math.Abs(difference)),("$d",now.ToString("dd-MM-yyyy HH:mm:ss",CultureInfo.InvariantCulture)),("$n",notes),("$f",folio),("$u",user),("$r",reason));
            if(Exec(c,tx,"UPDATE Lots SET Quantity=$q WHERE IdLot=$l AND IdProduct=$p;",("$q",(double)physical),("$l",snapshot.LotId),("$p",snapshot.ProductId))!=1) throw new InvalidOperationException("No se actualizó el lote.");
            Exec(c,tx,"INSERT INTO MovementDetails(IdMovement,IdLot,QuantityChange,QuantityBefore,QuantityAfter) VALUES($m,$l,$q,$b,$a);",("$m",movement),("$l",snapshot.LotId),("$q",(double)difference),("$b",(double)snapshot.Quantity),("$a",(double)physical));
            Exec(c,tx,"INSERT INTO CurrentStocks(IdProduct,TotalAmount) VALUES($p,(SELECT COALESCE(SUM(Quantity),0) FROM Lots WHERE IdProduct=$p)) ON CONFLICT(IdProduct) DO UPDATE SET TotalAmount=excluded.TotalAmount;",("$p",snapshot.ProductId));
            if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",snapshot.ProductId)))!=0) throw new InvalidOperationException("No se pudo conciliar el inventario.");
        }
        Exec(c,tx,"INSERT INTO CountDetails(IdCount,IdLot,SystemQuantity,PhysicalQuantity,LastMovementDetailId,AdjustmentMovementId,Reason) VALUES($c,$l,$s,$p,$last,$m,$r);",("$c",count),("$l",snapshot.LotId),("$s",(double)snapshot.Quantity),("$p",(double)physical),("$last",snapshot.LastDetailId),("$m",movement),("$r",reason));
        tx.Commit(); return new(count,folio,stale,snapshot.Quantity,physical);
    }
    public List<CountRow> History()
    {
        using var c=Open(); using var cmd=Cmd(c,null,"""
            SELECT c.IdCount,c.RegisterDate,p.ProductName,l.LotCode,d.SystemQuantity,d.PhysicalQuantity,
            CASE WHEN d.AdjustmentMovementId IS NOT NULL THEN 'Ajustado' WHEN c.Notes LIKE '[REFERENCIA DESACTUALIZADA] %' THEN 'Referencia desactualizada' WHEN d.SystemQuantity=d.PhysicalQuantity THEN 'Sin diferencia' ELSE 'Pendiente de revisión' END,
            COALESCE(t.Folio,'—'),u.UserCredencial,COALESCE(d.Reason,''),COALESCE(c.Notes,'')
            FROM Counts c JOIN CountDetails d ON d.IdCount=c.IdCount JOIN Lots l ON l.IdLot=d.IdLot JOIN Products p ON p.IdProduct=l.IdProduct JOIN UserAccess u ON u.IdUserAccess=c.IdUserAccess LEFT JOIN TransactionHistory t ON t.IdMovement=d.AdjustmentMovementId ORDER BY c.IdCount DESC;
            """);
        using var r=cmd.ExecuteReader(); var rows=new List<CountRow>();
        while(r.Read()) { var b=r.GetDecimal(4); var a=r.GetDecimal(5); rows.Add(new(r.GetInt64(0),r.GetString(1),r.GetString(2),r.GetString(3),b,a,a-b,r.GetString(6),r.GetString(7),r.GetString(8),r.GetString(9),r.GetString(10))); }
        return rows;
    }
}
