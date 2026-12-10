using FluentValidation;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Shared.Validators;

public static class IsbnValidator
{
    public static IRuleBuilderOptions<T, string?> IsbnRule<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        if (ruleBuilder is IRuleBuilderInitial<T, string?> initialRuleBuilder)
        {
            initialRuleBuilder.Cascade(CascadeMode.Stop);
        }

        return ruleBuilder
            .NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_BOOK_ISBN_REQUIRED)
            .Must(BeAValidIsbn).WithMessage(ResourceMessagesException.VALIDATION_BOOK_ISBN_INVALID);
    }

    public static bool BeAValidIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        var cleanIsbn = isbn.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();

        return cleanIsbn.Length switch
        {
            10 => IsValidIsbn10(cleanIsbn),
            13 => IsValidIsbn13(cleanIsbn),
            _ => false
        };
    }

    private static bool IsValidIsbn10(string isbn)
    {
        int sum = 0;

        for (int i = 0; i < 9; i++)
        {
            if (!char.IsDigit(isbn[i]))
                return false;

            sum += (isbn[i] - '0') * (10 - i);
        }

        char checkChar = isbn[9];
        int checkDigit = checkChar == 'X' ? 10 : (checkChar - '0');

        if (checkChar != 'X' && !char.IsDigit(checkChar))
            return false;

        sum += checkDigit * 1;

        return sum % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        if (!isbn.All(char.IsDigit))
            return false;

        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = isbn[i] - '0';
            sum += (i % 2 == 0) ? digit * 1 : digit * 3;
        }

        int remainder = sum % 10;
        int expectedCheckDigit = remainder == 0 ? 0 : 10 - remainder;

        return (isbn[12] - '0') == expectedCheckDigit;
    }
}
