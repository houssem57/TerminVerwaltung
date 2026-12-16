using System.Security.Cryptography;

namespace TerminMeister.Daten;

// Speichert Passwörter als PBKDF2-Hash im Format "Runden.Salt.Hash", nie im Klartext
public static class Passwort
{
    private const int Runden = 600_000;
    private const int Laenge = 32;

    public static string Hashen(string passwort)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return $"{Runden}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(Ableiten(passwort, salt, Runden))}";
    }

    public static bool Pruefen(string passwort, string gespeichert)
    {
        var teile = gespeichert.Split('.');
        var hash = Ableiten(passwort, Convert.FromBase64String(teile[1]), int.Parse(teile[0]));
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(teile[2]));
    }

    private static byte[] Ableiten(string passwort, byte[] salt, int runden) =>
        Rfc2898DeriveBytes.Pbkdf2(passwort, salt, runden, HashAlgorithmName.SHA256, Laenge);
}
