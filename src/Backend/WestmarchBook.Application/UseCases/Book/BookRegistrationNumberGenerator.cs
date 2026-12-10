using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace WestmarchBook.Application.UseCases.Book;

public static partial class BookRegistrationNumberGenerator
{
    private static readonly HashSet<string> AuthorConnectors = new(StringComparer.OrdinalIgnoreCase)
    {
        "de", "da", "do", "das", "dos", "e", "em", "a", "o", "as", "os"
    };

    private static readonly HashSet<string> TitleConnectors = new(StringComparer.OrdinalIgnoreCase)
    {
        "de", "da", "do", "das", "dos", "e", "em", "para", "por", "com",
        "a", "o", "as", "os", "um", "uma", "uns", "umas"
    };

    private const int MaxAuthorInitials = 4;
    private const int MaxTitleInitials = 6;

    /// <summary>
    /// Validates the required book fields needed to compose a registration number.
    /// </summary>
    public static IReadOnlyList<string> GetMissingRequiredFields(
        string? title,
        string? primaryAuthorName,
        string? publicationYearText,
        string? edition)
    {
        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
            missing.Add("Nome / Título do Livro");

        if (string.IsNullOrWhiteSpace(primaryAuthorName))
            missing.Add("Autor(es)");

        if (!int.TryParse(publicationYearText?.Trim(), out var year) || year <= 0)
            missing.Add("Ano de Publicação");

        if (string.IsNullOrWhiteSpace(edition))
            missing.Add("Edição");

        return missing;
    }

    /// <summary>
    /// Generates a unique copy registration code using the library pattern
    /// <c>AUTHOR-TITLEYY.RRRR.EDITION.BOOKID</c> with <see cref="RandomNumberGenerator"/>.
    /// </summary>
    public static string Generate(
        string title,
        string primaryAuthorName,
        int publicationYear,
        string edition,
        int bookId,
        IReadOnlySet<string>? existingRegistrationNumbers = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Título é obrigatório.", nameof(title));

        if (string.IsNullOrWhiteSpace(primaryAuthorName))
            throw new ArgumentException("Autor é obrigatório.", nameof(primaryAuthorName));

        if (publicationYear <= 0)
            throw new ArgumentException("Ano de publicação inválido.", nameof(publicationYear));

        if (string.IsNullOrWhiteSpace(edition))
            throw new ArgumentException("Edição é obrigatória.", nameof(edition));

        var authorInitials = ExtractInitials(primaryAuthorName, AuthorConnectors, MaxAuthorInitials, "AU");
        var titleInitials = ExtractInitials(title, TitleConnectors, MaxTitleInitials, "LV");
        var yearPart = (Math.Abs(publicationYear) % 100).ToString("D2", CultureInfo.InvariantCulture);
        var editionPart = ParseEditionCode(edition);
        var bookIdPart = (bookId > 0 ? bookId : 1).ToString(CultureInfo.InvariantCulture);

        for (var attempt = 0; attempt < 1000; attempt++)
        {
            var randomPart = RandomNumberGenerator.GetInt32(0, 10000).ToString("D4", CultureInfo.InvariantCulture);
            var candidate = $"{authorInitials}-{titleInitials}{yearPart}.{randomPart}.{editionPart}.{bookIdPart}";

            if (existingRegistrationNumbers is null || !existingRegistrationNumbers.Contains(candidate))
            {
                return candidate.Length <= 50 ? candidate : candidate[..50];
            }
        }

        throw new InvalidOperationException("Não foi possível gerar um número de registro único para o livro.");
    }

    /// <summary>
    /// Extracts the numeric edition value, or returns <c>0</c> for special/non-numeric editions.
    /// </summary>
    public static string ParseEditionCode(string? edition)
    {
        if (string.IsNullOrWhiteSpace(edition))
            return "0";

        var match = FirstDigitsRegex().Match(edition.Trim());
        if (match.Success && int.TryParse(match.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var numericEdition))
        {
            return numericEdition.ToString(CultureInfo.InvariantCulture);
        }

        return "0";
    }

    internal static string ExtractInitials(string value, HashSet<string> connectors, int maxLength, string fallback)
    {
        var tokens = TokenizeAsciiAlphanumeric(value);
        if (tokens.Count == 0)
            return fallback;

        var meaningful = tokens.Where(token => !connectors.Contains(token)).ToList();
        var source = meaningful.Count > 0 ? meaningful : tokens;

        var builder = new StringBuilder(Math.Min(source.Count, maxLength));
        foreach (var token in source)
        {
            builder.Append(char.ToUpperInvariant(token[0]));
            if (builder.Length >= maxLength)
                break;
        }

        return builder.Length > 0 ? builder.ToString() : fallback;
    }

    private static List<string> TokenizeAsciiAlphanumeric(string input)
    {
        var normalized = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            sb.Append(char.IsLetterOrDigit(ch) ? ch : ' ');
        }

        return sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex FirstDigitsRegex();
}
