using Almacen_Sistema.BaseDirectory;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Globalization;

namespace Almacen_Sistema.Services.Reports;

public sealed class AcademicReportService
{
    public const string Stock = "Existencias actuales";
    public const string Entries = "Entradas por periodo";
    public const string Exits = "Salidas por periodo";
    public const string History = "Historial de movimientos";
    public const string Restock = "Reabastecimiento";
    public const string Expiring = "Próximos a caducar";
    public const string Expired = "Lotes caducados (almacén)";
    public const string RegisteredExpired = "Caducados registrados";
    public const string Returns = "Devoluciones a proveedores";
    public static string[] ReportNames => [Stock, Entries, Exits, History, Restock, Expiring, Expired, RegisteredExpired, Returns];

    private const string StockSql = """
        SELECT a.ProductName AS Producto,a.TypeSale AS Unidad,a.TotalQuantity AS Existencia,
               a.LotCount AS Lotes,a.MiniumStock AS Minimo,
               CASE WHEN a.Active=1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
        FROM AcademicStockSummary a
        WHERE ($inactive=1 OR a.Active=1)
        ORDER BY a.ProductName;
        """;
    private const string RestockSql = """
        SELECT a.ProductName AS Producto,a.TypeSale AS Unidad,a.TotalQuantity AS Existencia,
               a.MiniumStock AS Minimo,
               CASE WHEN a.MiniumStock IS NULL THEN NULL ELSE MAX(a.MiniumStock-a.TotalQuantity,0) END AS Faltante,
               CASE WHEN a.MiniumStock IS NULL THEN 'Mínimo sin definir' WHEN a.TotalQuantity=0 THEN 'Agotado' ELSE 'En mínimo o debajo' END AS Estado
        FROM AcademicStockSummary a
        WHERE a.Active=1 AND (a.MiniumStock IS NULL OR a.TotalQuantity<=a.MiniumStock)
        ORDER BY a.MiniumStock IS NULL,a.TotalQuantity,a.ProductName;
        """;
    private const string ExpirySql = """
        SELECT p.ProductName AS Producto,p.TypeSale AS Unidad,l.LotCode AS Lote,l.Quantity AS Existencia,
               l.ExpirationDate AS Caducidad,CAST(julianday(l.ExpirationDate)-julianday($today) AS INTEGER) AS Dias,
               CASE WHEN l.ExpirationDate<$today THEN 'Caducado' ELSE 'Próximo a caducar' END AS Estado
        FROM Lots l JOIN Products p ON p.IdProduct=l.IdProduct
        WHERE l.Quantity>0 AND l.ExpirationDate IS NOT NULL
          AND (($expired=1 AND l.ExpirationDate<$today) OR ($expired=0 AND l.ExpirationDate BETWEEN $today AND $limit))
          AND ($inactive=1 OR p.Active=1)
        ORDER BY l.ExpirationDate,p.ProductName,l.LotCode;
        """;
    private const string HistorySql = """
        WITH movements AS (
          SELECT substr(t.RegisterDate,7,4)||'-'||substr(t.RegisterDate,4,2)||'-'||substr(t.RegisterDate,1,2)||substr(t.RegisterDate,11) AS Fecha,
                 COALESCE(t.Folio,'LEG-'||t.IdMovement) AS Folio,t.TypeMovement AS Tipo,p.ProductName AS Producto,p.TypeSale AS Unidad,
                 COALESCE(l.LotCode,'Sin lote histórico') AS Lote,COALESCE(abs(d.QuantityChange),t.Quantity) AS Cantidad,
                 COALESCE(d.QuantityChange,CASE t.TypeMovement WHEN 'Entrada' THEN t.Quantity WHEN 'Salida' THEN -t.Quantity END) AS Variacion,
                 d.QuantityBefore AS Antes,d.QuantityAfter AS Despues,COALESCE(s.SupplierName,'—') AS Proveedor,
                 COALESCE(u.UserCredencial,'Sin usuario histórico') AS Usuario,COALESCE(t.Reason,'—') AS Motivo,COALESCE(t.Notes,'') || COALESCE((SELECT ' | Devolución: '||r.Folio FROM SupplierReturns r WHERE r.ExitDetailId=d.IdMovementDetail),'') AS Observaciones
          FROM TransactionHistory t JOIN Products p ON p.IdProduct=t.IdProduct
          LEFT JOIN MovementDetails d ON d.IdMovement=t.IdMovement LEFT JOIN Lots l ON l.IdLot=d.IdLot
          LEFT JOIN Suppliers s ON s.IdSupplier=t.IdSupplier LEFT JOIN UserAccess u ON u.IdUserAccess=t.IdUserAccess
          WHERE t.Confirmed=1
          UNION ALL
          SELECT r.RegisterDate,r.Folio,'Piso directo',p.ProductName,p.TypeSale,'No aplica',d.Quantity,0,NULL,NULL,s.SupplierName,u.UserCredencial,COALESCE(r.Notes,''),COALESCE(d.Notes,'')
          FROM Receipts r JOIN ReceiptDetails d ON d.IdReceipt=r.IdReceipt JOIN Products p ON p.IdProduct=d.IdProduct
          JOIN Suppliers s ON s.IdSupplier=r.IdSupplier JOIN UserAccess u ON u.IdUserAccess=r.IdUserAccess
          WHERE d.Destination='Piso'
          UNION ALL
          SELECT r.RegisterDate,r.Folio,'Devolución',p.ProductName,p.TypeSale,i.LabelLot,i.Quantity,0,NULL,NULL,s.SupplierName,u.UserCredencial,i.Reason,'Estado: '||r.State||' | Origen: '||i.Origin||' | '||r.Notes||COALESCE(' | Salida: '||t.Folio,'')
          FROM SupplierReturns r JOIN Incidents i ON i.IdIncident=r.IdIncident JOIN Products p ON p.IdProduct=i.IdProduct JOIN Suppliers s ON s.IdSupplier=i.IdSupplier JOIN UserAccess u ON u.IdUserAccess=r.IdUserAccess LEFT JOIN MovementDetails md ON md.IdMovementDetail=r.ExitDetailId LEFT JOIN TransactionHistory t ON t.IdMovement=md.IdMovement
        )
        SELECT * FROM movements
        WHERE ($kind='Todos' OR Tipo=$kind)
          AND ($start IS NULL OR substr(Fecha,1,10)>=$start)
          AND ($end IS NULL OR substr(Fecha,1,10)<=$end)
        ORDER BY Fecha DESC,Folio DESC,Lote;
        """;

    public DataTable Query(string report, DateTime? start, DateTime? end, string kind, string search, int days, bool includeInactive, DateTime today)
    {
        if(days<0 || days>365) throw new ArgumentException("El horizonte debe estar entre 0 y 365 días.");
        bool historic=report is Entries or Exits or History or RegisteredExpired or Returns;
        if(historic && start.HasValue && end.HasValue && start.Value.Date>end.Value.Date) throw new ArgumentException("La fecha inicial no puede superar la final.");
        string Day(DateTime d)=>d.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        using var c=DatabaseManager.Instance.CreateConnection(); c.Open();
        using var cmd=c.CreateCommand();
        switch(report)
        {
            case Stock: cmd.CommandText=StockSql; cmd.Parameters.AddWithValue("$inactive",includeInactive?1:0); break;
            case Restock: cmd.CommandText=RestockSql; break;
            case Expiring: case Expired:
                cmd.CommandText=ExpirySql;
                cmd.Parameters.AddWithValue("$today",Day(today)); cmd.Parameters.AddWithValue("$limit",Day(today.AddDays(days)));
                cmd.Parameters.AddWithValue("$expired",report==Expired?1:0); cmd.Parameters.AddWithValue("$inactive",includeInactive?1:0); break;
            case RegisteredExpired: case Returns:
                cmd.CommandText=report==RegisteredExpired
                    ? "SELECT Folio,Fecha,Producto,Lote,Cantidad,Proveedor,Origen,Caducidad,Observaciones FROM AcademicExpiredIncidents WHERE ($start IS NULL OR substr(Fecha,1,10)>=$start) AND ($end IS NULL OR substr(Fecha,1,10)<=$end) ORDER BY Fecha DESC;"
                    : "SELECT Folio,Fecha,Producto,Proveedor,Origen,Lote,Cantidad,Estado,Repuesto,Motivo,FolioSalida,FolioIncidencia,Observaciones FROM AcademicReturns WHERE ($start IS NULL OR substr(Fecha,1,10)>=$start) AND ($end IS NULL OR substr(Fecha,1,10)<=$end) ORDER BY Fecha DESC;";
                cmd.Parameters.AddWithValue("$start",start.HasValue?(object)Day(start.Value):DBNull.Value);
                cmd.Parameters.AddWithValue("$end",end.HasValue?(object)Day(end.Value):DBNull.Value); break;
            case Entries: case Exits: case History:
                cmd.CommandText=HistorySql;
                cmd.Parameters.AddWithValue("$kind",report==Entries?"Entrada":report==Exits?"Salida":kind);
                cmd.Parameters.AddWithValue("$start",start.HasValue?(object)Day(start.Value):DBNull.Value);
                cmd.Parameters.AddWithValue("$end",end.HasValue?(object)Day(end.Value):DBNull.Value); break;
            default: throw new ArgumentException("Selecciona un reporte válido.");
        }
        using var reader=cmd.ExecuteReader();
        // Columnas tipadas de forma explícita: evita inferencias erróneas si el primer valor SQLite es NULL.
        var result=new DataTable();
        var numeric=new HashSet<string>{"Existencia","Minimo","Faltante","Cantidad","Variacion","Antes","Despues","Repuesto"};
        var integers=new HashSet<string>{"Lotes","Dias"};
        for(int i=0;i<reader.FieldCount;i++) { var name=reader.GetName(i); result.Columns.Add(name,numeric.Contains(name)?typeof(decimal):integers.Contains(name)?typeof(long):typeof(string)); }
        var term=search.Trim();
        while(reader.Read())
        {
            var values=new object[reader.FieldCount];
            for(int i=0;i<values.Length;i++) values[i]=reader.IsDBNull(i)?DBNull.Value:numeric.Contains(reader.GetName(i))?(object)reader.GetDecimal(i):integers.Contains(reader.GetName(i))?(object)reader.GetInt64(i):reader.GetString(i);
            if(term.Length>0 && !values.Any(v=>Convert.ToString(v,CultureInfo.CurrentCulture)?.Contains(term,StringComparison.OrdinalIgnoreCase)==true)) continue;
            result.Rows.Add(values);
        }
        return result;
    }
}
