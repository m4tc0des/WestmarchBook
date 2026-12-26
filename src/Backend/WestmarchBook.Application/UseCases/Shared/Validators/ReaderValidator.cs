using System.Text.RegularExpressions;
using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Enums;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Shared.Validators;

public static partial class ReaderValidatorExtensions
{
    [GeneratedRegex(@"^[A-Za-z0-9]{4,13}[0-9Xx]$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex RgPatternRegex();

    public static string SanitizeDigits(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : new string(value.Where(char.IsDigit).ToArray());
    }

    public static string SanitizeRg(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
    }

    public static IRuleBuilderOptions<T, string> PhoneRule<T>(this IRuleBuilderInitial<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_READER_PHONE_REQUIRED)
            .Matches(@"^(\+?55\s?)?(\(?\d{2}\)?\s?)?(9\d{4}|\d{4})-?\d{4}$")
            .WithMessage(ResourceMessagesException.VALIDATION_READER_PHONE_INVALID);
    }

    public static IRuleBuilderOptions<T, string?> OptionalCpfRule<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(cpf => string.IsNullOrWhiteSpace(cpf) || BeAValidCpf(cpf))
            .WithMessage(ResourceMessagesException.VALIDATION_READER_DOCUMENTNUMBER_INVALID);
    }

    public static IRuleBuilderOptions<T, string?> OptionalRgRule<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(rg => string.IsNullOrWhiteSpace(rg) || BeAValidRg(rg))
            .WithMessage(ResourceMessagesException.VALIDATION_READER_RG_INVALID);
    }

    private static bool BeAValidRg(string? rg)
    {
        if (string.IsNullOrWhiteSpace(rg))
            return false;

        var trimmed = rg.Trim();
        if (trimmed.Length > 20)
            return false;

        var cleaned = trimmed.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "");
        return RgPatternRegex().IsMatch(cleaned);
    }

    private static bool BeAValidCpf(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        Span<int> digits = stackalloc int[11];
        var count = 0;

        foreach (var c in cpf.AsSpan())
        {
            if (!char.IsAsciiDigit(c))
                continue;

            if (count == 11)
                return false;

            digits[count++] = c - '0';
        }

        if (count != 11)
            return false;

        var firstDigit = digits[0];
        var allEqual = true;
        for (var i = 1; i < 11; i++)
        {
            if (digits[i] != firstDigit)
            {
                allEqual = false;
                break;
            }
        }

        if (allEqual)
            return false;

        var sum = 0;
        for (var i = 0; i < 9; i++)
            sum += digits[i] * (10 - i);

        var remainder = sum % 11;
        var digit1 = remainder < 2 ? 0 : 11 - remainder;

        if (digits[9] != digit1)
            return false;

        sum = 0;
        for (var i = 0; i < 10; i++)
            sum += digits[i] * (11 - i);

        remainder = sum % 11;
        var digit2 = remainder < 2 ? 0 : 11 - remainder;

        return digits[10] == digit2;
    }
}

public class AddressValidator : AbstractValidator<RequestAddressJson>
{
    public AddressValidator()
    {
        RuleFor(a => a.City)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_READER_ADDRESS_CITY_REQUIRED);

        RuleFor(a => a.StateUf)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_READER_ADDRESS_STATE_INVALID)
            .Must(uf =>
            {
                var trimmed = uf?.Trim();
                return !string.IsNullOrWhiteSpace(trimmed)
                    && !int.TryParse(trimmed, out _)
                    && Enum.TryParse<StateUf>(trimmed, true, out _);
            })
            .WithMessage(ResourceMessagesException.VALIDATION_READER_ADDRESS_STATE_INVALID);

        When(a => !string.IsNullOrWhiteSpace(a.ZipCode), () =>
        {
            RuleFor(a => a.ZipCode)
                .Must(zip => zip.Count(char.IsDigit) == 8)
                .WithMessage(ResourceMessagesException.VALIDATION_READER_ADDRESS_ZIPCODE_INVALID);
        });
    }
}
