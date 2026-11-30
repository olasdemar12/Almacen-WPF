using Almacen_Sistema.BaseDirectory;
using Microsoft.Data.Sqlite;

namespace Almacen_Sistema.Services.Security;

public sealed class AccountSecurityService
{
    private static SqliteConnection Open()
    {
        var c=DatabaseManager.Instance.CreateConnection();
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    private static SqliteCommand Cmd(SqliteConnection c,SqliteTransaction? tx,string sql,params (string Name,object? Value)[] args)
    {
        var cmd=c.CreateCommand(); cmd.Transaction=tx; cmd.CommandText=sql;
        foreach(var (name,value) in args) cmd.Parameters.AddWithValue(name,value??DBNull.Value);
        return cmd;
    }
    private static int Exec(SqliteConnection c,SqliteTransaction? tx,string sql,params (string,object?)[] args)
    { using var cmd=Cmd(c,tx,sql,args); return cmd.ExecuteNonQuery(); }
    private static object? Scalar(SqliteConnection c,SqliteTransaction? tx,string sql,params (string,object?)[] args)
    { using var cmd=Cmd(c,tx,sql,args); return cmd.ExecuteScalar(); }
    // Migración 002: se ejecuta antes de permitir cualquier inicio de sesión.
    public static void Initialize()
    {
        using var c=Open();
        var version=Convert.ToInt32(Scalar(c,null,"PRAGMA user_version;"));
        if (version is 2 or 3) return;
        if (version!=1) throw new InvalidOperationException("Se requiere la migración académica 001 (user_version=1).");
        Exec(c,null,"PRAGMA secure_delete=ON;");
        using(var tx=c.BeginTransaction(deferred:false))
        {
            if(Convert.ToInt32(Scalar(c,tx,"PRAGMA user_version;"))!=1) throw new InvalidOperationException("La versión de la base cambió. Reinicia la aplicación.");
            Exec(c,tx,"""
                CREATE TABLE AccountSecurity(
                  IdUserAccess INTEGER PRIMARY KEY REFERENCES UserAccess(IdUserAccess),
                  SecurityQuestion TEXT NOT NULL CHECK(length(trim(SecurityQuestion))>0),
                  AnswerHash TEXT NOT NULL CHECK(length(AnswerHash)>0),
                  FailedAttempts INTEGER NOT NULL DEFAULT 0 CHECK(FailedAttempts>=0),
                  LockedUntil INTEGER NOT NULL DEFAULT 0 CHECK(LockedUntil>=0)
                );
                """);
            var rows=new List<(int Id,string Password)>();
            using(var cmd=Cmd(c,tx,"SELECT IdUserAccess,PasswordUser FROM UserAccess;"))
            using(var r=cmd.ExecuteReader()) while(r.Read()) rows.Add((r.GetInt32(0),r.GetString(1)));
            foreach(var row in rows)
                if(Exec(c,tx,"UPDATE UserAccess SET PasswordUser=$hash WHERE IdUserAccess=$id;",("$hash",PasswordProtection.Hash(row.Password)),("$id",row.Id))!=1) throw new InvalidOperationException("No se pudo proteger una credencial.");
            Exec(c,tx,"PRAGMA user_version=2;");
            tx.Commit();
        }
        // Elimina páginas libres antiguas de esta base. No borra copias previas del archivo.
        Exec(c,null,"VACUUM;");
        Exec(c,null,"PRAGMA wal_checkpoint(TRUNCATE);");
    }
    public int Authenticate(string username,string password)
    {
        using var c=Open(); using var cmd=Cmd(c,null,"SELECT IdUserAccess,PasswordUser FROM UserAccess WHERE UserCredencial=$u;",("$u",username.Trim()));
        using var r=cmd.ExecuteReader();
        if(!r.Read()) return 0;
        return PasswordProtection.Verify(password.Trim(),r.GetString(1))?r.GetInt32(0):0;
    }
    private static void ValidateNewPassword(string password)
    {
        if(password.Length<8 || password.Length>40 || password!=password.Trim() || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("La nueva contraseña debe tener de 8 a 40 caracteres, sin espacios al inicio o al final.");
    }
    private static void VerifyCurrent(SqliteConnection c,SqliteTransaction tx,int id,string password)
    {
        var hash=Scalar(c,tx,"SELECT PasswordUser FROM UserAccess WHERE IdUserAccess=$id;",("$id",id)) as string;
        if(hash is null || !PasswordProtection.Verify(password.Trim(),hash)) throw new InvalidOperationException("La contraseña actual no es correcta.");
    }
    public void ChangePassword(int id,string current,string password)
    {
        ValidateNewPassword(password);
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        VerifyCurrent(c,tx,id,current);
        if(Exec(c,tx,"UPDATE UserAccess SET PasswordUser=$h WHERE IdUserAccess=$id;",("$h",PasswordProtection.Hash(password)),("$id",id))!=1) throw new InvalidOperationException("Cuenta inexistente.");
        tx.Commit();
    }
    public void ConfigureRecovery(int id,string current,string question,string answer)
    {
        question=question.Trim(); answer=PasswordProtection.NormalizeAnswer(answer);
        if(question.Length<5 || question.Length>160 || answer.Length<4 || answer.Length>160) throw new InvalidOperationException("Pregunta de 5 a 160 caracteres y respuesta de 4 a 160 caracteres.");
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        VerifyCurrent(c,tx,id,current);
        Exec(c,tx,"""
            INSERT INTO AccountSecurity(IdUserAccess,SecurityQuestion,AnswerHash) VALUES($id,$q,$a)
            ON CONFLICT(IdUserAccess) DO UPDATE SET SecurityQuestion=excluded.SecurityQuestion,AnswerHash=excluded.AnswerHash,FailedAttempts=0,LockedUntil=0;
            """,("$id",id),("$q",question),("$a",PasswordProtection.Hash(answer)));
        tx.Commit();
    }
    public string? GetQuestion(string username)
    {
        using var c=Open(); return Scalar(c,null,"SELECT s.SecurityQuestion FROM AccountSecurity s JOIN UserAccess u ON u.IdUserAccess=s.IdUserAccess WHERE u.UserCredencial=$u;",("$u",username.Trim())) as string;
    }
    public void Recover(string username,string answer,string password)
    {
        ValidateNewPassword(password);
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        int id,attempts; long locked; string hash;
        using(var cmd=Cmd(c,tx,"SELECT s.IdUserAccess,s.AnswerHash,s.FailedAttempts,s.LockedUntil FROM AccountSecurity s JOIN UserAccess u ON u.IdUserAccess=s.IdUserAccess WHERE u.UserCredencial=$u;",("$u",username.Trim())))
        using(var r=cmd.ExecuteReader())
        {
            if(!r.Read()) throw new InvalidOperationException("Cuenta sin recuperación configurada o datos incorrectos.");
            id=r.GetInt32(0); hash=r.GetString(1); attempts=r.GetInt32(2); locked=r.GetInt64(3);
        }
        long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if(locked>now) throw new InvalidOperationException("Recuperación temporalmente bloqueada. Intenta de nuevo más tarde.");
        if(locked!=0) attempts=0;
        if(!PasswordProtection.Verify(PasswordProtection.NormalizeAnswer(answer),hash))
        {
            attempts++;
            Exec(c,tx,"UPDATE AccountSecurity SET FailedAttempts=$n,LockedUntil=$t WHERE IdUserAccess=$id;",("$n",attempts),("$t",attempts>=5?now+300:0L),("$id",id));
            tx.Commit();
            throw new InvalidOperationException(attempts>=5?"Respuesta incorrecta. Recuperación bloqueada durante cinco minutos.":"Respuesta de seguridad incorrecta.");
        }
        Exec(c,tx,"UPDATE UserAccess SET PasswordUser=$h WHERE IdUserAccess=$id;",("$h",PasswordProtection.Hash(password)),("$id",id));
        Exec(c,tx,"UPDATE AccountSecurity SET FailedAttempts=0,LockedUntil=0 WHERE IdUserAccess=$id;",("$id",id));
        tx.Commit();
    }
    public void CreateAccount(string username,string password)
    {
        username=username.Trim(); ValidateNewPassword(password);
        if(username.Length<5 || username.Length>40) throw new InvalidOperationException("Usuario de 5 a 40 caracteres.");
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        if(Convert.ToInt64(Scalar(c,tx,"SELECT COUNT(*) FROM UserAccess WHERE UserCredencial=$u;",("$u",username)))!=0) throw new InvalidOperationException("El usuario ya existe.");
        Exec(c,tx,"INSERT INTO UserAccess(UserCredencial,PasswordUser) VALUES($u,$h);",("$u",username),("$h",PasswordProtection.Hash(password)));
        tx.Commit();
    }
    public int FindUserId(string username)
    { using var c=Open(); return Convert.ToInt32(Scalar(c,null,"SELECT IdUserAccess FROM UserAccess WHERE UserCredencial=$u;",("$u",username.Trim()))??0); }
}
