using System.Security.Cryptography;

namespace LibraryApp;

/// <summary>
/// Hashes and verifies passwords. Passwords are never stored in plain text:
/// each password is salted with a random 16-byte salt and hashed with
/// PBKDF2 (SHA-256, 100,000 iterations). Hashes and salts are stored
/// as Base64 strings on the Member.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;
    private const int Iterations = 100_000;

    /// <summary>
    /// Hashes a password with a freshly generated random salt.
    /// Returns (hash, salt), both Base64 encoded.
    /// </summary>
    public static (string Hash, string Salt) Hash(string password)
    {
        if (password is null)
            throw new ArgumentNullException(nameof(password));

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSizeBytes);

        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    /// <summary>
    /// Verifies a password against a stored Base64 hash and salt.
    /// Compares the computed hash to the stored hash in constant time.
    /// </summary>
    public static bool Verify(string password, string storedHash, string storedSalt)
    {
        if (password is null || string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(storedSalt))
            return false;

        byte[] salt;
        byte[] expectedHash;

        try
        {
            salt = Convert.FromBase64String(storedSalt);
            expectedHash = Convert.FromBase64String(storedHash);
        }
        catch (FormatException)
        {
            // Corrupted stored credentials can never match.
            return false;
        }

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expectedHash.Length);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
