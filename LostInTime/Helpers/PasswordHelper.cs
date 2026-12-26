using System.Security.Cryptography;

namespace LostInTime.Helpers;

/// <summary>
/// Şifreleri PBKDF2 ile özetler (hash). Veritabanında şifrenin kendisi değil, geri
/// çevrilemeyen özeti saklanır. Biçim: PBKDF2$tekrar$tuz$özet
/// </summary>
public static class PasswordHelper
{
    private const int SaltSize = 16;          // bayt
    private const int HashSize = 32;          // bayt
    private const int Iterations = 210_000;   // tahmin denemelerini yavaşlatır
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public static string HashPassword(string password)
    {
        // Rastgele tuz sayesinde aynı şifreyi kullanan iki kişinin özeti farklı olur.
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        string[] parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out int iterations))
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);
            // Sabit süreli karşılaştırma: süre farkından bilgi sızmaz.
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            return false; // veritabanındaki kayıt bozulmuş
        }
    }
}
