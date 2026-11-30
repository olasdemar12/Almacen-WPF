using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.AcademicMovements;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Almacen_Sistema.Services.Movements.Academic;

public sealed class AcademicMovementService
{
    private static SqliteConnection Open()
    {
        var c = DatabaseManager.Instance.CreateConnection();
        try { c.Open(); using var cmd = c.CreateCommand(); cmd.CommandText = "PRAGMA foreign_keys=ON;"; cmd.ExecuteNonQuery(); return c; }
        catch { c.Dispose(); throw; }
    }
    private static SqliteCommand Command(SqliteConnection c, SqliteTransaction? tx, string sql, params (string Name, object? Value)[] args)
    {
        var cmd = c.CreateCommand(); cmd.Transaction = tx; cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }
    private static int Execute(SqliteConnection c, SqliteTransaction tx, string sql, params (string, object?)[] args)
    { using var cmd = Command(c, tx, sql, args); return cmd.ExecuteNonQuery(); }
    private static object? Scalar(SqliteConnection c, SqliteTransaction tx, string sql, params (string, object?)[] args)
    { using var cmd = Command(c, tx, sql, args); return cmd.ExecuteScalar(); }
    private static long Insert(SqliteConnection c, SqliteTransaction tx, string sql, params (string, object?)[] args)
    { Execute(c, tx, sql, args); return Convert.ToInt64(Scalar(c, tx, "SELECT last_insert_rowid();")); }
    public List<MovementProduct> Products()
    {
        using var c = Open(); using var cmd = Command(c, null, "SELECT IdProduct,ProductName,TypeSale FROM Products WHERE Active=1 ORDER BY ProductName;");
        using var r = cmd.ExecuteReader(); var rows = new List<MovementProduct>();
        while(r.Read()) rows.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2))); return rows;
    }
    public List<MovementSupplier> Suppliers(int productId)
    {
        using var c = Open(); using var cmd = Command(c, null, "SELECT s.IdSupplier,s.SupplierName FROM Suppliers s JOIN ProductSuppliers ps ON ps.IdSupplier=s.IdSupplier WHERE ps.IdProduct=$p AND s.Active=1 ORDER BY s.SupplierName;", ("$p",productId));
        using var r = cmd.ExecuteReader(); var rows = new List<MovementSupplier>();
        while(r.Read()) rows.Add(new(r.GetInt32(0),r.GetString(1))); return rows;
    }
    public List<MovementLot> Lots(int productId)
    {
        using var c = Open(); using var cmd = Command(c, null, "SELECT IdLot,LotCode,Quantity,ExpirationDate,IsLegacy FROM Lots WHERE IdProduct=$p ORDER BY ExpirationDate IS NULL,ExpirationDate,IdLot;", ("$p",productId));
        using var r = cmd.ExecuteReader(); var rows = new List<MovementLot>();
        while(r.Read()) rows.Add(new(r.GetInt32(0),r.GetString(1),r.GetDecimal(2),r.IsDBNull(3)?null:r.GetString(3),r.GetBoolean(4))); return rows;
    }
    public MovementResult Register(MovementRequest x)
    {
        if(x.Kind is not ("Entrada" or "Salida" or "Piso")) throw new InvalidOperationException("Selecciona una operación válida.");
        if(x.OperationId == Guid.Empty || x.UserId <= 0 || x.ProductId <= 0) throw new InvalidOperationException("Sesión o producto inválido.");
        if(x.Quantity <= 0 || x.Quantity > 100000000m || decimal.Round(x.Quantity,4) != x.Quantity) throw new InvalidOperationException("Cantidad positiva, máximo 100 millones y cuatro decimales.");
        if(string.IsNullOrWhiteSpace(x.Reason)) throw new InvalidOperationException("El motivo es obligatorio.");
        var incoming = x.Kind != "Salida"; var floor = x.Kind == "Piso";
        if(incoming && x.SupplierId is null) throw new InvalidOperationException("Selecciona un proveedor asociado al producto.");
        if(!floor && x.LotId is null) throw new InvalidOperationException("Selecciona un lote.");
        var token = x.OperationId.ToString("N");
        var folio = (floor?"REC-":incoming?"ENT-":"SAL-") + token;
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        // No se permite repetir el identificador de una operación confirmada.
        if(Convert.ToInt64(Scalar(c,tx,"SELECT (SELECT COUNT(*) FROM TransactionHistory WHERE Folio IN ($ent,$sal))+(SELECT COUNT(*) FROM Receipts WHERE Folio=$r);",("$ent","ENT-"+token),("$sal","SAL-"+token),("$r","REC-"+token)))!=0)
            throw new InvalidOperationException("Esta operación ya fue registrada. Actualiza el historial.");
        if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM UserAccess WHERE IdUserAccess=$u;",("$u",x.UserId)))!=1) throw new InvalidOperationException("Usuario de sesión inexistente.");
        string unit; bool? requires;
        using(var cmd=Command(c,tx,"SELECT TypeSale,RequiresExpiration FROM Products WHERE IdProduct=$p AND Active=1;",("$p",x.ProductId)))
        using(var r=cmd.ExecuteReader())
        { if(!r.Read()) throw new InvalidOperationException("Producto inexistente o inactivo."); unit=r.GetString(0); requires=r.IsDBNull(1)?null:r.GetBoolean(1); }
        if(unit.Equals("Unidad",StringComparison.OrdinalIgnoreCase) && decimal.Truncate(x.Quantity)!=x.Quantity) throw new InvalidOperationException("El producto por unidad requiere cantidad entera.");
        if(incoming && Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM ProductSuppliers ps JOIN Suppliers s ON s.IdSupplier=ps.IdSupplier WHERE ps.IdProduct=$p AND ps.IdSupplier=$s AND s.Active=1;",("$p",x.ProductId),("$s",x.SupplierId)))!=1) throw new InvalidOperationException("Proveedor inactivo o no asociado al producto.");
        var now=DateTime.Now; var stamp=now.ToString("dd-MM-yyyy HH:mm:ss",CultureInfo.InvariantCulture); var iso=now.ToString("yyyy-MM-dd HH:mm:ss.fffffff",CultureInfo.InvariantCulture);
        var day=now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture); var reason=x.Reason.Trim(); var notes=x.Notes.Trim();
        decimal before=0,after=0; string? expiry=null; bool legacy=false;
        if(!floor)
        {
            using(var cmd=Command(c,tx,"SELECT Quantity,ExpirationDate,IsLegacy FROM Lots WHERE IdLot=$l AND IdProduct=$p;",("$l",x.LotId),("$p",x.ProductId)))
            using(var r=cmd.ExecuteReader())
            { if(!r.Read()) throw new InvalidOperationException("El lote no pertenece al producto seleccionado."); before=r.GetDecimal(0); expiry=r.IsDBNull(1)?null:r.GetString(1); legacy=r.GetBoolean(2); }
            if(incoming)
            {
                if(legacy) throw new InvalidOperationException("Usa un lote nuevo para recibir mercancía; el lote migrado solo conserva el saldo heredado.");
                if(requires is null || requires.Value != (expiry is not null)) throw new InvalidOperationException("Revisa la política de caducidad y la fecha del lote.");
                if(expiry is not null && string.CompareOrdinal(expiry,day)<0) throw new InvalidOperationException("No se admite una entrada normal de mercancía caducada.");
            }
            else if(reason.Equals("Abastecimiento a piso",StringComparison.OrdinalIgnoreCase) && ((expiry is not null && string.CompareOrdinal(expiry,day)<0) || (expiry is null && requires != false)))
                throw new InvalidOperationException("No abastezcas piso desde un lote caducado o con fecha pendiente. Verifica la mercancía.");
            after=before+(incoming?x.Quantity:-x.Quantity);
            if(after<0) throw new InvalidOperationException($"Existencia insuficiente. Disponible: {before:0.####}.");
            // La base heredada debe coincidir antes de cambiar el saldo.
            if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",x.ProductId)))!=0)
                throw new InvalidOperationException("El inventario presenta diferencias. No se confirmó el movimiento.");
        }
        long? receipt=null;
        if(incoming)
        {
            receipt=Insert(c,tx,"INSERT INTO Receipts(Folio,IdSupplier,IdUserAccess,RegisterDate,Notes) VALUES($f,$s,$u,$d,$n);",("$f","REC-"+token),("$s",x.SupplierId),("$u",x.UserId),("$d",iso),("$n",reason+" | "+notes));
            Execute(c,tx,"INSERT INTO ReceiptDetails(IdReceipt,IdProduct,IdLot,Destination,Quantity,Notes) VALUES($r,$p,$l,$dest,$q,$n);",("$r",receipt),("$p",x.ProductId),("$l",floor?null:x.LotId),("$dest",floor?"Piso":"Almacen"),("$q",(double)x.Quantity),("$n",notes));
        }
        if(floor) { tx.Commit(); return new(folio,null,null); }
        // Una sola conexión y transacción para todo el movimiento.
        if(Execute(c,tx,"UPDATE Lots SET Quantity=$after,ReceivedDate=CASE WHEN $entry=1 THEN COALESCE(ReceivedDate,$day) ELSE ReceivedDate END WHERE IdLot=$l AND IdProduct=$p;",("$after",(double)after),("$entry",incoming?1:0),("$day",day),("$l",x.LotId),("$p",x.ProductId))!=1)
            throw new InvalidOperationException("El saldo del lote cambió. Actualiza y reintenta.");
        var movement=Insert(c,tx,"INSERT INTO TransactionHistory(IdProduct,TypeMovement,Quantity,RegisterDate,Notes,Confirmed,Folio,IdUserAccess,Reason,IdSupplier,IdReceipt) VALUES($p,$kind,$q,$date,$notes,1,$f,$u,$reason,$s,$r);",("$p",x.ProductId),("$kind",x.Kind),("$q",(double)x.Quantity),("$date",stamp),("$notes",notes),("$f",folio),("$u",x.UserId),("$reason",reason),("$s",incoming?x.SupplierId:null),("$r",receipt));
        Execute(c,tx,"INSERT INTO MovementDetails(IdMovement,IdLot,QuantityChange,QuantityBefore,QuantityAfter) VALUES($m,$l,$change,$before,$after);",("$m",movement),("$l",x.LotId),("$change",(double)(incoming?x.Quantity:-x.Quantity)),("$before",(double)before),("$after",(double)after));
        Execute(c,tx,"INSERT INTO CurrentStocks(IdProduct,TotalAmount) VALUES($p,(SELECT COALESCE(SUM(Quantity),0) FROM Lots WHERE IdProduct=$p)) ON CONFLICT(IdProduct) DO UPDATE SET TotalAmount=excluded.TotalAmount;",("$p",x.ProductId));
        Execute(c,tx,incoming?"INSERT INTO Tickets(IdProduct,RegisterDate,AmountReceived,Notes) VALUES($p,$d,$q,$n);":"INSERT INTO Outputs(IdProduct,RegisterDate,AmountWithDrawn,Notes) VALUES($p,$d,$q,$n);",("$p",x.ProductId),("$d",iso),("$q",(double)x.Quantity),("$n",reason+" | "+notes));
        if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",x.ProductId)))!=0) throw new InvalidOperationException("No se pudo conciliar el inventario.");
        tx.Commit(); return new(folio,before,after);
    }
    public List<MovementRow> History()
    {
        using var c=Open(); using var cmd=Command(c,null,"""
        SELECT t.RegisterDate AS Date,COALESCE(t.Folio,'LEG-'||t.IdMovement) AS Folio,t.TypeMovement AS Kind,p.ProductName,COALESCE(l.LotCode,'Sin lote histórico'),t.Quantity,d.QuantityBefore,d.QuantityAfter,COALESCE(s.SupplierName,'—'),COALESCE(u.UserCredencial,'Sin usuario histórico'),COALESCE(t.Reason,'—'),COALESCE(t.Notes,'')||COALESCE((SELECT ' | Devolución: '||r.Folio FROM SupplierReturns r WHERE r.ExitDetailId=d.IdMovementDetail),''),substr(t.RegisterDate,7,4)||'-'||substr(t.RegisterDate,4,2)||'-'||substr(t.RegisterDate,1,2)||substr(t.RegisterDate,11) AS SortDate
        FROM TransactionHistory t JOIN Products p ON p.IdProduct=t.IdProduct LEFT JOIN MovementDetails d ON d.IdMovement=t.IdMovement LEFT JOIN Lots l ON l.IdLot=d.IdLot LEFT JOIN Suppliers s ON s.IdSupplier=t.IdSupplier LEFT JOIN UserAccess u ON u.IdUserAccess=t.IdUserAccess WHERE t.Confirmed=1
        UNION ALL
        SELECT r.RegisterDate,r.Folio,'Piso directo',p.ProductName,'No aplica',d.Quantity,NULL,NULL,s.SupplierName,u.UserCredencial,COALESCE(r.Notes,''),COALESCE(d.Notes,''),r.RegisterDate FROM Receipts r JOIN ReceiptDetails d ON d.IdReceipt=r.IdReceipt JOIN Products p ON p.IdProduct=d.IdProduct JOIN Suppliers s ON s.IdSupplier=r.IdSupplier JOIN UserAccess u ON u.IdUserAccess=r.IdUserAccess WHERE d.Destination='Piso'
        UNION ALL
        SELECT r.RegisterDate,r.Folio,'Devolución',p.ProductName,i.LabelLot,i.Quantity,NULL,NULL,s.SupplierName,u.UserCredencial,i.Reason,'Estado: '||r.State||' | Origen: '||i.Origin||' | '||r.Notes||COALESCE(' | Salida: '||t.Folio,''),r.RegisterDate
        FROM SupplierReturns r JOIN Incidents i ON i.IdIncident=r.IdIncident JOIN Products p ON p.IdProduct=i.IdProduct JOIN Suppliers s ON s.IdSupplier=i.IdSupplier JOIN UserAccess u ON u.IdUserAccess=r.IdUserAccess LEFT JOIN MovementDetails md ON md.IdMovementDetail=r.ExitDetailId LEFT JOIN TransactionHistory t ON t.IdMovement=md.IdMovement
        ORDER BY SortDate DESC, Folio DESC;
        """);
        using var rd=cmd.ExecuteReader(); var rows=new List<MovementRow>();
        while(rd.Read()) rows.Add(new(rd.GetString(0),rd.GetString(1),rd.GetString(2),rd.GetString(3),rd.GetString(4),rd.GetDecimal(5),rd.IsDBNull(6)?null:rd.GetDecimal(6),rd.IsDBNull(7)?null:rd.GetDecimal(7),rd.GetString(8),rd.GetString(9),rd.GetString(10),rd.GetString(11)));
        return rows;
    }
}
