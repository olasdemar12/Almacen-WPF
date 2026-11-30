using System.Security.Cryptography;
using System.Text;

namespace Almacen_Sistema.Services.Security;

public static class PasswordProtection
{
    private const int Iterations = 600_000;
    private const string Algorithm = "PBKDF2-SHA256";
    public static string Hash(string secret)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(secret, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"{Algorithm}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    private static bool TryRead(string encoded, out byte[] salt, out byte[] hash)
    {
        salt = []; hash = [];
        var parts = encoded.Split('$');
        if(parts.Length != 4 || parts[0] != Algorithm || parts[1] != "600000") return false;
        try { salt=Convert.FromBase64String(parts[2]); hash=Convert.FromBase64String(parts[3]); return salt.Length==16 && hash.Length==32; }
        catch(FormatException) { return false; }
    }
    public static bool IsProtected(string encoded) => TryRead(encoded,out _,out _);
    public static bool Verify(string secret,string encoded)
    {
        if(!TryRead(encoded,out var salt,out var expected)) return false;
        var actual=Rfc2898DeriveBytes.Pbkdf2(secret,salt,Iterations,HashAlgorithmName.SHA256,32);
        return CryptographicOperations.FixedTimeEquals(actual,expected);
    }
    public static string NormalizeAnswer(string answer) => answer.Trim().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
}
