using System.Security.Cryptography;
using System.Text;
using GoogleForms.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GoogleForms.Infrastructure.Services;

/// <summary>
/// AES-256-CBC encryption service for classified question answers.
/// Key and IV are derived from configuration.
/// </summary>
public class EncryptionService : IEncryptionService
{
    private const string Prefix = "ENC::";
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(IConfiguration configuration)
    {
        var keyString = configuration["Encryption:Key"]
            ?? "DGAFormsDefaultKey123456789012!!";  // 32 chars → 256-bit
        var ivString  = configuration["Encryption:IV"]
            ?? "DGAFormsDefaultIV";                  // 16 chars → 128-bit

        _key = Encoding.UTF8.GetBytes(keyString.PadRight(32)[..32]);
        _iv  = Encoding.UTF8.GetBytes(ivString.PadRight(16)[..16]);
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;
        if (IsEncrypted(plainText)) return plainText;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV  = _iv;
        aes.Mode    = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        return Prefix + Convert.ToBase64String(cipherBytes);
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;
        if (!IsEncrypted(cipherText)) return cipherText;

        var base64 = cipherText[Prefix.Length..];
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV  = _iv;
        aes.Mode    = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(base64);
        var plainBytes  = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    public bool IsEncrypted(string value) =>
        !string.IsNullOrEmpty(value) && value.StartsWith(Prefix);
}
