using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Adliance.Buddy.Crypto;

/// <summary>
/// Password/value hashing based on PBKDF2 (via <c>Microsoft.AspNetCore.Cryptography.KeyDerivation</c>) and cryptographically
/// secure random strings. All members are static, stateless and thread-safe.
/// </summary>
/// <remarks>
/// <para>
/// Two hash versions exist and produce different results; a hash can only be verified with the version that created it:
/// </para>
/// <list type="bullet">
/// <item><description>V1 (<c>Hash</c>, <c>HashWithoutSalt</c>): PBKDF2 with HMAC-SHA1, 10,000 iterations, 32 byte output. Kept for
/// compatibility with existing hashes; prefer V2 for new data.</description></item>
/// <item><description>V2 (<c>HashV2</c>, <c>HashWithoutSaltV2</c>, <c>VerifyHashV2</c>): PBKDF2 with HMAC-SHA256, 600,000 iterations,
/// 32 byte output. Noticeably slower by design.</description></item>
/// </list>
/// <para>
/// The value is encoded as UTF-8; hashes are returned as base64 strings (44 characters). String salts are base64 encoded bytes;
/// generated salts are 16 random bytes. <see cref="Guid"/> salts use the UTF-16 bytes of <c>salt.ToString()</c>.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // store hash and salt
/// string hash = Crypto.HashV2(password, out string salt);
///
/// // later: verify
/// bool valid = Crypto.VerifyHashV2(enteredPassword, hash, salt);
/// </code>
/// </example>
public static class Crypto
{
    #region V1

    /// <summary>
    /// Calculate a V1 hash (PBKDF2-HMAC-SHA1) from a string value without a salt (an empty salt is used).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The computed hash.</returns>
    public static string HashWithoutSalt(string value)
    {
        return HashInternal(value, null);
    }

    /// <summary>
    /// Calculate a V1 hash (PBKDF2-HMAC-SHA1) from a string value with a random generated salt.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The generated salt (16 random bytes, base64 encoded). Store it next to the hash.</param>
    /// <returns>The computed hash.</returns>
    public static string Hash(string value, out string salt)
    {
        salt = GenerateRandomSalt();
        return Hash(value, salt);
    }

    /// <summary>
    /// Calculate a V1 hash (PBKDF2-HMAC-SHA1) from a string value with an optional salt.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The optional salt as a base64 string. <c>null</c> or empty means no salt (same as <see cref="HashWithoutSalt"/>).</param>
    /// <returns>The computed hash.</returns>
    /// <exception cref="FormatException">Thrown if the salt is an invalid base64 string.</exception>
    public static string Hash(string value, string? salt)
    {
        var saltBytes = salt != null ? GetSaltBytes(salt) : null;
        return HashInternal(value, saltBytes);
    }

    /// <summary>
    /// Calculate a V1 hash (PBKDF2-HMAC-SHA1) from a string value with a Guid salt, e.g. the ID of the entity.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The salt; the UTF-16 bytes of its string representation are used.</param>
    /// <returns>The computed hash.</returns>
    public static string Hash(string value, Guid salt)
    {
        return HashInternal(value, GetSaltBytes(salt));
    }

    private static string HashInternal(string value, byte[]? salt)
    {
        return Convert.ToBase64String(KeyDerivation.Pbkdf2(value, salt ?? Array.Empty<byte>(),
            KeyDerivationPrf.HMACSHA1, 10000, 256 / 8));
    }

    #endregion

    #region V2

    /// <summary>
    /// Calculate a V2 hash (PBKDF2-HMAC-SHA256) from a string value without salt (an empty salt is used).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The computed hash.</returns>
    public static string HashWithoutSaltV2(string value)
    {
        return HashInternalV2(value, null);
    }

    /// <summary>
    /// Calculate a V2 hash (PBKDF2-HMAC-SHA256) from a string value with a random generated salt.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The generated salt (16 random bytes, base64 encoded). Store it next to the hash.</param>
    /// <returns>The computed hash.</returns>
    public static string HashV2(string value, out string salt)
    {
        salt = GenerateRandomSalt();
        return HashV2(value, salt);
    }

    /// <summary>
    /// Calculate a V2 hash (PBKDF2-HMAC-SHA256) from a string value with a salt.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The salt as a base64 string.</param>
    /// <returns>The computed hash.</returns>
    /// <exception cref="FormatException">Thrown if the salt is an invalid base64 string.</exception>
    public static string HashV2(string value, string salt)
    {
        return HashInternalV2(value, GetSaltBytes(salt));
    }

    /// <summary>
    /// Calculate a V2 hash (PBKDF2-HMAC-SHA256) from a string value with a Guid salt, e.g. the ID of the entity.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="salt">The salt; the UTF-16 bytes of its string representation are used.</param>
    /// <returns>The computed hash.</returns>
    public static string HashV2(string value, Guid salt)
    {
        return HashInternalV2(value, GetSaltBytes(salt));
    }

    /// <summary>
    /// Verify a V2 hash by calculating a hash from a value without a salt and compare it to an existing hash.
    /// </summary>
    /// <param name="value">The value that should be hashed.</param>
    /// <param name="hash">The hash to compare to.</param>
    /// <returns>True if the hashes match, otherwise false.</returns>
    public static bool VerifyHashWithoutSaltV2(string value, string hash)
    {
        var hashToCompare = HashWithoutSaltV2(value);
        return hashToCompare == hash;
    }

    /// <summary>
    /// Verify a V2 hash by calculating a hash from a value with a salt and compare it to an existing hash.
    /// </summary>
    /// <param name="value">The value that should be hashed.</param>
    /// <param name="hash">The hash to compare to.</param>
    /// <param name="salt">The salt which should be used to calculate the hash.</param>
    /// <returns>True if the hashes match, otherwise false.</returns>
    /// <exception cref="FormatException">Thrown if the salt is an invalid base64 string.</exception>
    public static bool VerifyHashV2(string value, string hash, string salt)
    {
        var hashToCompare = HashV2(value, salt);
        return hashToCompare == hash;
    }

    /// <summary>
    /// Verify a V2 hash by calculating a hash from a value with a salt and compare it to an existing hash.
    /// </summary>
    /// <param name="value">The value that should be hashed.</param>
    /// <param name="hash">The hash to compare to.</param>
    /// <param name="salt">The salt which should be used to calculate the hash.</param>
    /// <returns>True if the hashes match, otherwise false.</returns>
    public static bool VerifyHashV2(string value, string hash, Guid salt)
    {
        var hashToCompare = HashV2(value, salt);
        return hashToCompare == hash;
    }

    private static string HashInternalV2(string value, byte[]? salt)
    {
        return Convert.ToBase64String(KeyDerivation.Pbkdf2(value, salt ?? Array.Empty<byte>(),
            KeyDerivationPrf.HMACSHA256, 600000, 256 / 8));
    }

    #endregion

    /// <summary>
    /// Generate a crypto secure random string.
    /// </summary>
    /// <param name="length">The desired string length. Must be greater than zero.</param>
    /// <param name="charSet">The set of characters that should be used for generating the random string. Each position picks a character
    /// uniformly from this string, so duplicate characters are more likely. Default: <c>A–Z</c>, <c>a–z</c> and <c>0–9</c>.</param>
    /// <returns>A crypto secure random string with the desired length and characters.</returns>
    /// <exception cref="ArgumentException">Thrown if <paramref name="length"/> is not greater than zero, or <paramref name="charSet"/> is
    /// <c>null</c>, empty or has fewer than two characters.</exception>
    public static string RandomString(int length,
        string charSet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789")
    {
        if (length <= 0)
        {
            throw new ArgumentException("length must be greater than zero", nameof(length));
        }

        if (string.IsNullOrEmpty(charSet))
        {
            throw new ArgumentException("charSet must not be empty", nameof(charSet));
        }

        if (charSet.Length < 2)
        {
            throw new ArgumentException("charSet must contain at least two characters", nameof(charSet));
        }

        var result = new char[length];

        for (var i = 0; i < length; i++)
        {
            result[i] = charSet[RandomNumberGenerator.GetInt32(charSet.Length)];
        }

        return new string(result);
    }

    private static string GenerateRandomSalt()
    {
        var saltBytes = new byte[128 / 8];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(saltBytes);
        }

        return Convert.ToBase64String(saltBytes);
    }

    private static byte[] GetSaltBytes(string base64Salt)
    {
        return Convert.FromBase64String(base64Salt);
    }

    private static byte[] GetSaltBytes(Guid salt)
    {
        return Encoding.Unicode.GetBytes(salt.ToString());
    }
}
