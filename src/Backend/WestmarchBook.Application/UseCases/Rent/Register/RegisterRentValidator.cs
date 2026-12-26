using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Rent.Register;

public class RegisterRentValidator : AbstractValidator<RequestRegisterRentJson>
{
    public RegisterRentValidator()
    {
        RuleFor(rent => rent.ReaderId)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_RENT_READER_REQUIRED);

        RuleFor(rent => rent.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RENT_ITEMS_REQUIRED)
            .Must(items => items.Select(i => i.BookCopyId).Distinct().Count() == items.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_RENT_BOOK_COPIES_DUPLICATED);

        RuleForEach(rent => rent.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.BookCopyId)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_RENT_BOOK_COPY_REQUIRED);

            item.When(i => i.ExpectedReturnDate.HasValue, () =>
            {
                item.RuleFor(i => i.ExpectedReturnDate!.Value)
                    .Must(expectedReturnDate => expectedReturnDate.Date >= DateTime.UtcNow.Date.AddDays(1))
                    .WithMessage(ResourceMessagesException.VALIDATION_RENT_EXPECTED_RETURN_DATE_FUTURE);
            });
        });
    }
}
