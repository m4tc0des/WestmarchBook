using FluentValidation;
using WestmarchBook.Application.UseCases.Shared.Validators;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Book;

public class BookValidator : AbstractValidator<RequestRegisterBookJson>
{
    public BookValidator()
    {
        RuleFor(book => book.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_TITLE_REQUIRED)
            .MaximumLength(150)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_TITLE_MAX_LENGTH);

        RuleFor(book => book.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_DESCRIPTION_REQUIRED)
            .MaximumLength(250)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_DESCRIPTION_MAX_LENGTH);

        RuleFor(book => book.PublicationYear)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLICATION_YEAR_INVALID)
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLICATION_YEAR_INVALID);

        When(book => !string.IsNullOrWhiteSpace(book.Edition), () =>
        {
            RuleFor(book => book.Edition)
                .MaximumLength(50)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_EDITION_MAX_LENGTH);
        });

        When(book => book.Volume.HasValue, () =>
        {
            RuleFor(book => book.Volume!.Value)
                .GreaterThan((short)0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_VOLUME_INVALID);
        });

        RuleFor(book => book.NumberPages)
            .Cascade(CascadeMode.Stop)
            .GreaterThan((short)0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_NUMBER_PAGES_INVALID)
            .LessThanOrEqualTo((short)1000)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_NUMBER_PAGES_INVALID)
            .When(book => book.NumberPages.HasValue);

        RuleFor(book => book.IsbnNumber)
            .IsbnRule()
            .MaximumLength(20)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ISBN_INVALID);

        RuleFor(book => book.CddNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_REQUIRED)
            .MaximumLength(20).WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_INVALID)
            .Matches(@"^\d{3}(\.\d+)?(/[A-Za-z0-9.]+)?$")
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_INVALID);

        RuleFor(book => book.AcquisitionType)
            .IsInEnum()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ACQUISITION_TYPE_INVALID);

        RuleFor(book => book.ItemTypeId)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ITEM_TYPE_REQUIRED);

        RuleFor(book => book.LanguageId)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_LANGUAGE_REQUIRED);

        RuleFor(book => book.PublisherId)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLISHER_REQUIRED);

        RuleFor(book => book.Authors)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHORS_REQUIRED)
            .Must(authors => authors.Distinct().Count() == authors.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHORS_DUPLICATED);

        RuleForEach(book => book.Authors)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHOR_ID_INVALID);

        RuleFor(book => book.Cutters)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTERS_REQUIRED)
            .Must(cutters => cutters.Select(c => c.AuthorId).Distinct().Count() == cutters.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTER_AUTHOR_MISMATCH)
            .Must(cutters => cutters.Select(c => (c.Code ?? string.Empty).Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == cutters.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTERS_DUPLICATED);

        RuleForEach(book => book.Cutters).ChildRules(cutter =>
        {
            cutter.RuleFor(c => c.AuthorId)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHOR_ID_INVALID);

            cutter.RuleFor(c => c.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_AUTHOR_CUTTER_REQUIRED)
                .MaximumLength(15)
                .WithMessage(ResourceMessagesException.VALIDATION_AUTHOR_CUTTER_INVALID)
                .Matches(@"^[A-Z][0-9]{2,4}[a-z]{0,3}$")
                .WithMessage(ResourceMessagesException.VALIDATION_AUTHOR_CUTTER_INVALID);
        });

        When(book =>
            book.Authors is { Count: > 0 } &&
            book.Authors.All(id => id > 0) &&
            book.Authors.Distinct().Count() == book.Authors.Count &&
            book.Cutters is { Count: > 0 }, () =>
        {
            RuleFor(book => book)
                .Must(book => HaveMatchingCuttersAndAuthors(book.Authors, book.Cutters))
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTER_AUTHOR_MISMATCH);
        });

        RuleFor(book => book.Genres)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRES_REQUIRED)
            .Must(genres => genres.Distinct().Count() == genres.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRES_DUPLICATED);

        RuleForEach(book => book.Genres)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRE_INVALID);

        ConfigureCopiesRules(RuleFor(book => book.Copies));
    }

    internal static void ConfigureCopiesRules<T>(IRuleBuilderInitial<T, IList<RequestBookCopyJson>?> ruleBuilder)
    {
        ruleBuilder
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_REGISTRATIONNUMBER_REQUIRED)
            .Must(copies => copies is not null && copies.All(c =>
                c is not null &&
                !string.IsNullOrWhiteSpace(c.RegistrationNumber) &&
                c.RegistrationNumber.Trim().Length <= 50))
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_REGISTRATIONNUMBER_REQUIRED)
            .Must(copies => copies is not null && copies.All(c =>
                string.IsNullOrWhiteSpace(c.TomboNumber) ||
                c.TomboNumber.Trim().Length <= 50))
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_TOMBO_MAX_LENGTH)
            .Must(copies => copies is not null && copies
                .Select(c => c.RegistrationNumber.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() == copies.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_BOOK_REGISTRATIONNUMBER_DUPLICATED);
    }

    internal static bool HaveMatchingCuttersAndAuthors(IList<int>? authors, IList<RequestBookCutterJson>? cutters)
    {
        if (authors is null || cutters is null)
            return false;

        var authorSet = authors.Distinct().OrderBy(id => id).ToList();
        var cutterAuthorSet = cutters.Select(c => c.AuthorId).OrderBy(id => id).ToList();
        return authorSet.Count == cutterAuthorSet.Count && authorSet.SequenceEqual(cutterAuthorSet);
    }
}
