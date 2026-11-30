using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.Services.Security;
using Microsoft.Data.Sqlite;
using System.IO;

namespace Almacen_Sistema.Services.Backup;

public sealed class AcademicBackupService
{
    private static SqliteConnection OpenFile(string path,SqliteOpenMode mode)
    {
        var c=new SqliteConnection(new SqliteConnectionStringBuilder { DataSource=path,Mode=mode,ForeignKeys=true,Pooling=false }.ToString());
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    private static string LivePath()
    { using var c=DatabaseManager.Instance.CreateConnection(); return Path.GetFullPath(c.DataSource); }
    private static string OtherPath(string path)
    {
        path=Path.GetFullPath(path);
        if(string.Equals(path,LivePath(),StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("No selecciones la base de datos activa.");
        return path;
    }
    private static object? Scalar(SqliteConnection c,string sql)
    { using var cmd=c.CreateCommand(); cmd.CommandText=sql; return cmd.ExecuteScalar(); }
    private static string Schema(SqliteConnection c)
    {
        using var cmd=c.CreateCommand(); cmd.CommandText="SELECT type,name,COALESCE(sql,'') FROM sqlite_master WHERE name NOT LIKE 'sqlite_%' ORDER BY type,name;";
        using var r=cmd.ExecuteReader(); var lines=new List<string>();
        while(r.Read()) lines.Add(r.GetString(0)+"\t"+r.GetString(1)+"\t"+r.GetString(2));
        return string.Join("\n",lines);
    }
    private static void Validate(SqliteConnection c,string expectedSchema)
    {
        if (Convert.ToInt32(Scalar(c, "PRAGMA user_version;")) != 3
            || Schema(c) != expectedSchema)
        {
            throw new InvalidOperationException(
                "El respaldo no corresponde al esquema académico actual (versión 3)."
            );
        }
        using (var cmd=c.CreateCommand())
        {
            cmd.CommandText="PRAGMA integrity_check;"; using var r=cmd.ExecuteReader();
            if(!r.Read() || r.GetString(0)!="ok" || r.Read()) throw new InvalidOperationException("El respaldo presenta daños de integridad.");
        }
        using(var cmd=c.CreateCommand())
        {
            cmd.CommandText="PRAGMA foreign_key_check;"; using var r=cmd.ExecuteReader();
            if(r.Read()) throw new InvalidOperationException("El respaldo tiene referencias inválidas.");
        }
        if(Convert.ToInt64(Scalar(c,"SELECT COUNT(*) FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;"))!=0) throw new InvalidOperationException("El respaldo tiene existencias sin conciliar.");
        if(Convert.ToInt64(Scalar(c,"SELECT COUNT(*) FROM UserAccess;"))==0) throw new InvalidOperationException("El respaldo no contiene cuentas de acceso.");
        using(var cmd=c.CreateCommand())
        {
            cmd.CommandText="SELECT PasswordUser FROM UserAccess UNION ALL SELECT AnswerHash FROM AccountSecurity;"; using var r=cmd.ExecuteReader();
            while(r.Read()) if(!PasswordProtection.IsProtected(r.GetString(0))) throw new InvalidOperationException("El respaldo contiene credenciales sin protección válida.");
        }
    }
    private static void Cleanup(string path)
    { foreach(var p in new[]{path,path+"-wal",path+"-shm",path+"-journal"}) { try { File.Delete(p); } catch { } } }
    private static void CopyValidated(SqliteConnection source,string path,string expectedSchema)
    {
        using var dest=OpenFile(path,SqliteOpenMode.ReadWriteCreate);
        source.BackupDatabase(dest);
        Scalar(dest,"PRAGMA journal_mode=DELETE;");
        using(var vacuum=dest.CreateCommand()) { vacuum.CommandText="VACUUM;"; vacuum.ExecuteNonQuery(); }
        Validate(dest,expectedSchema);
    }
    public void Export(string destination)
    {
        destination=OtherPath(destination);
        // Nunca escribir directamente sobre un respaldo preexistente mientras se genera.
        string tmp=destination+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var source=OpenFile(LivePath(),SqliteOpenMode.ReadOnly)) CopyValidated(source,tmp,Schema(source));
            File.Move(tmp,destination,true);
        }
        finally { Cleanup(tmp); }
    }
    public void ValidateBackup(string sourcePath)
    {
        sourcePath=OtherPath(sourcePath);
        using var live=OpenFile(LivePath(),SqliteOpenMode.ReadOnly);
        using var source=OpenFile(sourcePath,SqliteOpenMode.ReadOnly);
        Validate(source,Schema(live));
    }
    public string Restore(string sourcePath)
    {
        sourcePath=OtherPath(sourcePath);
        string livePath=LivePath();
        string safety=Path.Combine(Path.GetDirectoryName(livePath)!,"StockMaster.preventivo-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")[..8]+".db");
        string tmp=Path.Combine(Path.GetTempPath(),"StockMaster.restore-"+Guid.NewGuid().ToString("N")+".db");
        try
        {
            string schema;
            using(var live=OpenFile(livePath,SqliteOpenMode.ReadOnly)) schema=Schema(live);
            using(var source=OpenFile(sourcePath,SqliteOpenMode.ReadOnly)) CopyValidated(source,tmp,schema);
            Export(safety);
            SqliteConnection.ClearAllPools();
            try
            {
                using var source=OpenFile(tmp,SqliteOpenMode.ReadOnly);
                using var destination=OpenFile(livePath,SqliteOpenMode.ReadWrite);
                Validate(source,schema);
                source.BackupDatabase(destination);
                Validate(destination,schema);
            }
            catch(Exception restoreError)
            {
                try
                {
                    using var previous=OpenFile(safety,SqliteOpenMode.ReadOnly);
                    using var destination=OpenFile(livePath,SqliteOpenMode.ReadWrite);
                    previous.BackupDatabase(destination);
                    Validate(destination,schema);
                }
                catch(Exception rollbackError)
                {
                    throw new InvalidOperationException("No fue posible verificar la recuperación automática. Cierra la aplicación y conserva la copia preventiva: "+safety+". Error: "+rollbackError.Message,restoreError);
                }
                throw new InvalidOperationException("La restauración falló; se recuperó la copia preventiva: "+safety,restoreError);
            }
            SqliteConnection.ClearAllPools();
            return safety;
        }
        finally { Cleanup(tmp); }
    }
}
