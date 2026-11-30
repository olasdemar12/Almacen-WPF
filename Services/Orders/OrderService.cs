using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Orders;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Almacen_Sistema.Services.Orders;

public sealed class OrderService
{
    private static SqliteConnection Open() { var c=DatabaseManager.Instance.CreateConnection(); try { c.Open(); return c; } catch { c.Dispose(); throw; } }
    private static SqliteCommand Cmd(SqliteConnection c, SqliteTransaction? t, string sql, params (string Name,object? Value)[] args)
    { var cmd=c.CreateCommand(); cmd.Transaction=t; cmd.CommandText=sql; foreach(var (name,value) in args) cmd.Parameters.AddWithValue(name,value??DBNull.Value); return cmd; }
    private static int Exec(SqliteConnection c,SqliteTransaction t,string sql,params (string,object?)[] args) { using var q=Cmd(c,t,sql,args); return q.ExecuteNonQuery(); }
    private static object? Scalar(SqliteConnection c,SqliteTransaction? t,string sql,params (string,object?)[] args) { using var q=Cmd(c,t,sql,args); return q.ExecuteScalar(); }
    private static long Insert(SqliteConnection c,SqliteTransaction t,string sql,params (string,object?)[] args) { Exec(c,t,sql,args); return Convert.ToInt64(Scalar(c,t,"SELECT last_insert_rowid();")); }
    private static string Iso(DateTime d)=>d.ToString("yyyy-MM-dd HH:mm:ss.fffffff",CultureInfo.InvariantCulture);
    private static void CheckQuantity(decimal q,string unit) { if(q<=0 || q>100000000m || decimal.Round(q,4)!=q || (unit.Equals("Unidad",StringComparison.OrdinalIgnoreCase)&&decimal.Truncate(q)!=q)) throw new InvalidOperationException("Cantidad inválida para la unidad del producto."); }
    private static void CheckUser(SqliteConnection c,SqliteTransaction t,int user) { if(Convert.ToInt64(Scalar(c,t,"SELECT COUNT(*) FROM UserAccess WHERE IdUserAccess=$u;",("$u",user)))!=1) throw new InvalidOperationException("Usuario de sesión inexistente."); }
    public List<OrderSupplier> Suppliers() { using var c=Open(); using var q=Cmd(c,null,"SELECT IdSupplier,SupplierName,Active FROM Suppliers ORDER BY SupplierName;"); using var r=q.ExecuteReader(); var a=new List<OrderSupplier>(); while(r.Read()) a.Add(new(r.GetInt32(0),r.GetString(1),r.GetBoolean(2))); return a; }
    public List<OrderProduct> Products(int supplier) { using var c=Open(); using var q=Cmd(c,null,"SELECT p.IdProduct,p.ProductName,p.TypeSale FROM Products p JOIN ProductSuppliers ps ON ps.IdProduct=p.IdProduct JOIN Suppliers s ON s.IdSupplier=ps.IdSupplier WHERE p.Active=1 AND s.Active=1 AND s.IdSupplier=$s ORDER BY p.ProductName;",("$s",supplier)); using var r=q.ExecuteReader(); var a=new List<OrderProduct>(); while(r.Read()) a.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2))); return a; }
    public List<OrderLot> Lots(int product) { using var c=Open(); using var q=Cmd(c,null,"SELECT l.IdLot,l.LotCode,l.Quantity,l.ExpirationDate FROM Lots l JOIN Products p ON p.IdProduct=l.IdProduct WHERE l.IdProduct=$p AND l.IsLegacy=0 AND p.Active=1 AND p.RequiresExpiration IS NOT NULL AND p.RequiresExpiration=(l.ExpirationDate IS NOT NULL) AND (l.ExpirationDate IS NULL OR l.ExpirationDate >= $day) ORDER BY l.ExpirationDate IS NULL,l.ExpirationDate,l.IdLot;",("$p",product),("$day",DateTime.Today.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture))); using var r=q.ExecuteReader(); var a=new List<OrderLot>(); while(r.Read()) a.Add(new(r.GetInt32(0),r.GetString(1),r.GetDecimal(2),r.IsDBNull(3)?null:r.GetString(3))); return a; }
    public string Create(int user,int supplier,Guid token,IReadOnlyList<OrderDraft> lines,string notes)
    {
        if(token==Guid.Empty || lines.Count==0 || lines.Select(x=>(x.ProductId,x.Destination)).Distinct().Count()!=lines.Count) throw new InvalidOperationException("Agrega líneas únicas por producto y destino.");
        using var c=Open(); using var t=c.BeginTransaction(deferred:false); CheckUser(c,t,user);
        if(Convert.ToInt64(Scalar(c,t,"SELECT COUNT(*) FROM Suppliers WHERE IdSupplier=$s AND Active=1;",("$s",supplier)))!=1) throw new InvalidOperationException("Proveedor inactivo o inexistente.");
        var folio="PED-"+token.ToString("N");
        var id=Insert(c,t,"INSERT INTO Orders(Folio,IdSupplier,IdUserAccess,RegisterDate,Notes) VALUES($f,$s,$u,$d,$n);",("$f",folio),("$s",supplier),("$u",user),("$d",Iso(DateTime.Now)),("$n",notes.Trim()));
        foreach(var x in lines) {
            if(x.Destination is not ("Almacen" or "Piso")) throw new InvalidOperationException("Destino inválido.");
            var unit=Scalar(c,t,"SELECT p.TypeSale FROM Products p JOIN ProductSuppliers ps ON ps.IdProduct=p.IdProduct WHERE p.IdProduct=$p AND p.Active=1 AND ps.IdSupplier=$s;",("$p",x.ProductId),("$s",supplier)) as string ?? throw new InvalidOperationException("Producto inactivo o sin asociación al proveedor.");
            CheckQuantity(x.Quantity,unit);
            Exec(c,t,"INSERT INTO OrderDetails(IdOrder,IdProduct,Destination,Quantity) VALUES($o,$p,$dest,$q);",("$o",id),("$p",x.ProductId),("$dest",x.Destination),("$q",(double)x.Quantity));
        }
        t.Commit(); return folio;
    }
    public List<OrderHeader> History(int? supplier) {
        using var c=Open(); using var q=Cmd(c,null,"""
        SELECT o.IdOrder,o.Folio,o.RegisterDate,s.SupplierName,u.UserCredencial,COALESCE(o.Notes,''),
        CASE WHEN EXISTS(SELECT 1 FROM AcademicOrderProgress a WHERE a.IdOrder=o.IdOrder AND a.PendingQuantity < -0.0000001) THEN 'Con excedente' || CASE WHEN EXISTS(SELECT 1 FROM AcademicOrderProgress a WHERE a.IdOrder=o.IdOrder AND a.PendingQuantity > 0.0000001) THEN ' y pendientes' ELSE '' END
        WHEN NOT EXISTS(SELECT 1 FROM AcademicOrderProgress a WHERE a.IdOrder=o.IdOrder AND a.ReceivedQuantity>0) THEN 'Pendiente'
        WHEN EXISTS(SELECT 1 FROM AcademicOrderProgress a WHERE a.IdOrder=o.IdOrder AND a.PendingQuantity>0.0000001) THEN 'Parcial' ELSE 'Completo' END
        FROM Orders o JOIN Suppliers s ON s.IdSupplier=o.IdSupplier JOIN UserAccess u ON u.IdUserAccess=o.IdUserAccess WHERE ($s IS NULL OR o.IdSupplier=$s) ORDER BY o.IdOrder DESC;
        """,("$s",supplier)); using var r=q.ExecuteReader(); var a=new List<OrderHeader>(); while(r.Read()) a.Add(new(r.GetInt64(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetString(5),r.GetString(6))); return a;
    }
    public List<OrderLine> Lines(long order) {
        using var c=Open(); using var q=Cmd(c,null,"SELECT a.IdOrderDetail,a.IdProduct,p.ProductName,p.TypeSale,a.Destination,a.OrderedQuantity,a.ReceivedQuantity FROM AcademicOrderProgress a JOIN Products p ON p.IdProduct=a.IdProduct WHERE a.IdOrder=$o ORDER BY a.IdOrderDetail;",("$o",order)); using var r=q.ExecuteReader(); var a=new List<OrderLine>(); while(r.Read()) a.Add(new(r.GetInt64(0),r.GetInt32(1),r.GetString(2),r.GetString(3),r.GetString(4),decimal.Round(r.GetDecimal(5),4),decimal.Round(r.GetDecimal(6),4))); return a;
    }
    public List<ReceiptRow> Receipts(long order) {
        using var c=Open(); using var q=Cmd(c,null,"SELECT r.Folio,r.RegisterDate,p.ProductName,d.Destination,COALESCE(l.LotCode,'No aplica'),d.Quantity,u.UserCredencial,COALESCE(r.Notes,'') || CASE WHEN length(trim(COALESCE(d.Notes,'')))>0 THEN ' | '||d.Notes ELSE '' END FROM Receipts r JOIN ReceiptDetails d ON d.IdReceipt=r.IdReceipt JOIN Products p ON p.IdProduct=d.IdProduct JOIN UserAccess u ON u.IdUserAccess=r.IdUserAccess LEFT JOIN Lots l ON l.IdLot=d.IdLot WHERE r.IdOrder=$o ORDER BY r.IdReceipt DESC,d.IdReceiptDetail;",("$o",order)); using var r=q.ExecuteReader(); var a=new List<ReceiptRow>(); while(r.Read()) a.Add(new(r.GetString(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetDecimal(5),r.GetString(6),r.GetString(7))); return a;
    }
    public string Receive(int user,long order,Guid token,IReadOnlyList<ReceiptDraft> lines,string notes)
    {
        if(token==Guid.Empty || lines.Count==0 || lines.Select(x=>(x.LineId,x.LotId)).Distinct().Count()!=lines.Count) throw new InvalidOperationException("Agrega líneas de recepción únicas por renglón y lote.");
        using var c=Open(); using var t=c.BeginTransaction(deferred:false); CheckUser(c,t,user);
        var supplier=Scalar(c,t,"SELECT IdSupplier FROM Orders WHERE IdOrder=$o;",("$o",order)) ?? throw new InvalidOperationException("Pedido inexistente.");
        var now=DateTime.Now; var iso=Iso(now); var stamp=now.ToString("dd-MM-yyyy HH:mm:ss",CultureInfo.InvariantCulture); var day=now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        var folio="REC-"+token.ToString("N"); var receipt=Insert(c,t,"INSERT INTO Receipts(Folio,IdSupplier,IdOrder,IdUserAccess,RegisterDate,Notes) VALUES($f,$s,$o,$u,$d,$n);",("$f",folio),("$s",supplier),("$o",order),("$u",user),("$d",iso),("$n","Recepción de pedido | "+notes.Trim()));
        foreach(var x in lines) {
            int product; string dest,unit; decimal pending; bool? expiryPolicy;
            using(var q=Cmd(c,t,"SELECT a.IdProduct,a.Destination,p.TypeSale,a.PendingQuantity,p.RequiresExpiration FROM AcademicOrderProgress a JOIN Products p ON p.IdProduct=a.IdProduct WHERE a.IdOrder=$o AND a.IdOrderDetail=$l AND p.Active=1;",("$o",order),("$l",x.LineId))) using(var r=q.ExecuteReader()) { if(!r.Read()) throw new InvalidOperationException("Renglón ajeno al pedido o producto inactivo."); product=r.GetInt32(0); dest=r.GetString(1); unit=r.GetString(2); pending=decimal.Round(r.GetDecimal(3),4); expiryPolicy=r.IsDBNull(4)?null:r.GetBoolean(4); }
            CheckQuantity(x.Quantity,unit);
            if(x.Quantity>Math.Max(0,pending) && string.IsNullOrWhiteSpace(x.Notes)) throw new InvalidOperationException("Documenta el excedente en la observación del renglón.");
            if((dest=="Almacen")!=x.LotId.HasValue) throw new InvalidOperationException("Almacén requiere lote; piso no admite lote.");
            decimal before=0,after=0;
            if(dest=="Almacen") {
                if(Convert.ToInt64(Scalar(c,t,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",product)))!=0) throw new InvalidOperationException("Inventario sin conciliar.");
                using(var q=Cmd(c,t,"SELECT Quantity,ExpirationDate,IsLegacy FROM Lots WHERE IdLot=$l AND IdProduct=$p;",("$l",x.LotId),("$p",product))) using(var r=q.ExecuteReader()) { if(!r.Read()) throw new InvalidOperationException("Lote ajeno al producto."); string? exp=r.IsDBNull(1)?null:r.GetString(1); if(r.GetBoolean(2)||expiryPolicy is null||expiryPolicy.Value!=(exp is not null)||(exp is not null&&string.CompareOrdinal(exp,day)<0)) throw new InvalidOperationException("Lote no apto para recepción."); before=decimal.Round(r.GetDecimal(0),4); after=before+x.Quantity; }
            }
            var detail=Insert(c,t,"INSERT INTO ReceiptDetails(IdReceipt,IdOrder,IdOrderDetail,IdProduct,IdLot,Destination,Quantity,Notes) VALUES($r,$o,$l,$p,$lot,$dest,$q,$n);",("$r",receipt),("$o",order),("$l",x.LineId),("$p",product),("$lot",x.LotId),("$dest",dest),("$q",(double)x.Quantity),("$n",x.Notes.Trim()));
            if(dest=="Piso") continue;
            if(Exec(c,t,"UPDATE Lots SET Quantity=$q,ReceivedDate=COALESCE(ReceivedDate,$day) WHERE IdLot=$l AND IdProduct=$p;",("$q",(double)after),("$day",day),("$l",x.LotId),("$p",product))!=1) throw new InvalidOperationException("No se actualizó el lote.");
            var mov=Insert(c,t,"INSERT INTO TransactionHistory(IdProduct,TypeMovement,Quantity,RegisterDate,Notes,Confirmed,Folio,IdUserAccess,Reason,IdSupplier,IdReceipt) VALUES($p,'Entrada',$q,$d,$n,1,$f,$u,'Recepción de pedido',$s,$r);",("$p",product),("$q",(double)x.Quantity),("$d",stamp),("$n",x.Notes.Trim()),("$f","ENT-"+token.ToString("N")+"-"+detail.ToString(CultureInfo.InvariantCulture)),("$u",user),("$s",supplier),("$r",receipt));
            Exec(c,t,"INSERT INTO MovementDetails(IdMovement,IdLot,QuantityChange,QuantityBefore,QuantityAfter) VALUES($m,$l,$q,$b,$a);",("$m",mov),("$l",x.LotId),("$q",(double)x.Quantity),("$b",(double)before),("$a",(double)after));
            Exec(c,t,"INSERT INTO CurrentStocks(IdProduct,TotalAmount) VALUES($p,(SELECT COALESCE(SUM(Quantity),0) FROM Lots WHERE IdProduct=$p)) ON CONFLICT(IdProduct) DO UPDATE SET TotalAmount=excluded.TotalAmount;",("$p",product));
            Exec(c,t,"INSERT INTO Tickets(IdProduct,RegisterDate,AmountReceived,Notes) VALUES($p,$d,$q,$n);",("$p",product),("$d",iso),("$q",(double)x.Quantity),("$n","Recepción de pedido | "+x.Notes.Trim()));
            if(Convert.ToInt64(Scalar(c,t,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE IdProduct=$p AND abs(Difference)>0.0000001;",("$p",product)))!=0) throw new InvalidOperationException("No se pudo conciliar el inventario.");
        }
        t.Commit(); return folio;
    }
}
