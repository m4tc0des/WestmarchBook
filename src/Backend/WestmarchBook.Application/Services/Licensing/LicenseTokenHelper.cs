using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WestmarchBook.Application.Services.Licensing;

public sealed record LicenseTokenPayload(
    string InstallationId,
    string ClientName,
    DateTime IssuedAtUtc,
    DateTime ExpiresAtUtc,
    string LicenseId,
    bool IsLifetime = false);

public static class LicenseTokenHelper
{
    public const string TokenPrefix = "WB1";

    public const string DefaultPublicKeySpkiBase64 =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE2hY/spgcwcUMqppLGPFZ2PccN535DerbAdiJSJ2/+nmAnDgkOwPWjdIdKAt/kgMYRTfCB1KJs5DtksmSFa5vuQ==";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static string GenerateInstallationId()
    {
        Span<byte> bytes = stackalloc byte[6];
        RandomNumberGenerator.Fill(bytes);
        var hex = Convert.ToHexString(bytes);
        return $"WB-{hex[..4]}-{hex[4..8]}-{hex[8..12]}";
    }

    public static string ExtractToken(string? rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return string.Empty;

        var trimmed = rawInput.Trim();
        var prefixIndex = trimmed.IndexOf($"{TokenPrefix}.", StringComparison.Ordinal);
        if (prefixIndex < 0)
            return trimmed;

        var fromPrefix = trimmed[prefixIndex..];
        var endIndex = fromPrefix.IndexOfAny(['\r', '\n', ' ', '\t']);
        return (endIndex >= 0 ? fromPrefix[..endIndex] : fromPrefix).Trim();
    }

    public static bool TryVerifyToken(
        string? rawLicenseKey,
        out LicenseTokenPayload? payload,
        string? publicKeySpkiBase64 = null)
    {
        payload = null;
        var token = ExtractToken(rawLicenseKey);
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var parts = token.Split('.');
        if (parts.Length != 3 || !string.Equals(parts[0], TokenPrefix, StringComparison.Ordinal))
            return false;

        try
        {
            var payloadBytes = Base64UrlDecode(parts[1]);
            var signatureBytes = Base64UrlDecode(parts[2]);
            var publicKeyBytes = Convert.FromBase64String(publicKeySpkiBase64 ?? DefaultPublicKeySpkiBase64);

            using var ecdsa = ECDsa.Create();
            ecdsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);

            var signedBytes = Encoding.UTF8.GetBytes(parts[1]);
            if (!ecdsa.VerifyData(signedBytes, signatureBytes, HashAlgorithmName.SHA256))
                return false;

            var deserialized = JsonSerializer.Deserialize<LicenseTokenPayload>(payloadBytes, JsonOptions);
            if (deserialized is null
                || string.IsNullOrWhiteSpace(deserialized.InstallationId)
                || string.IsNullOrWhiteSpace(deserialized.ClientName))
            {
                return false;
            }

            payload = deserialized;
            return true;
        }
        catch (System.Exception)
        {
            payload = null;
            return false;
        }
    }

    public static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static byte[] Base64UrlDecode(string input)
    {
        var padded = input
            .Replace('-', '+')
            .Replace('_', '/');

        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }

        return Convert.FromBase64String(padded);
    }
}
