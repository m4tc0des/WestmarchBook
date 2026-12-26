using FluentValidation;
using WestmarchBook.Application.UseCases.Shared.Validators;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Book.Update;

public class UpdateBookValidator : AbstractValidator<RequestUpdateBookJson>
{
    public UpdateBookValidator()
    {
        When(book => book.Title is not null, () =>
        {
            RuleFor(book => book.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_TITLE_REQUIRED)
                .MaximumLength(150)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_TITLE_MAX_LENGTH);
        });

        When(book => book.Description is not null, () =>
        {
            RuleFor(book => book.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_DESCRIPTION_REQUIRED)
                .MaximumLength(250)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_DESCRIPTION_MAX_LENGTH);
        });

        When(book => book.PublicationYear.HasValue, () =>
        {
            RuleFor(book => book.PublicationYear!.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLICATION_YEAR_INVALID)
                .LessThanOrEqualTo(DateTime.UtcNow.Year + 1)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLICATION_YEAR_INVALID);
        });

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

        When(book => book.NumberPages.HasValue, () =>
        {
            RuleFor(book => book.NumberPages!.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThan((short)0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_NUMBER_PAGES_INVALID)
                .LessThanOrEqualTo((short)1000)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_NUMBER_PAGES_INVALID);
        });

        When(book => book.IsbnNumber is not null, () =>
        {
            RuleFor(book => book.IsbnNumber)
                .IsbnRule()
                .MaximumLength(20)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ISBN_INVALID);
        });

        When(book => book.CddNumber is not null, () =>
        {
            RuleFor(book => book.CddNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_REQUIRED)
                .MaximumLength(20).WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_INVALID)
                .Matches(@"^\d{3}(\.\d+)?(/[A-Za-z0-9.]+)?$")
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CDD_INVALID);
        });

        When(book => book.AcquisitionType.HasValue, () =>
        {
            RuleFor(book => book.AcquisitionType!.Value)
                .IsInEnum()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ACQUISITION_TYPE_INVALID);
        });

        When(book => book.ItemTypeId.HasValue, () =>
        {
            RuleFor(book => book.ItemTypeId!.Value)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_ITEM_TYPE_REQUIRED);
        });

        When(book => book.LanguageId.HasValue, () =>
        {
            RuleFor(book => book.LanguageId!.Value)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_LANGUAGE_REQUIRED);
        });

        When(book => book.PublisherId.HasValue, () =>
        {
            RuleFor(book => book.PublisherId!.Value)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_PUBLISHER_REQUIRED);
        });

        When(book => book.Authors is not null, () =>
        {
            RuleFor(book => book.Authors!)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHORS_REQUIRED)
                .Must(authors => authors.Distinct().Count() == authors.Count)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHORS_DUPLICATED);

            RuleForEach(book => book.Authors!)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_AUTHOR_ID_INVALID);
        });

        When(book => book.Cutters is not null, () =>
        {
            RuleFor(book => book.Cutters!)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTERS_REQUIRED)
                .Must(cutters => cutters.Select(c => c.AuthorId).Distinct().Count() == cutters.Count)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTER_AUTHOR_MISMATCH)
                .Must(cutters => cutters.Select(c => (c.Code ?? string.Empty).Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == cutters.Count)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTERS_DUPLICATED);

            RuleForEach(book => book.Cutters!).ChildRules(cutter =>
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
        });

        When(book =>
            book.Authors is { Count: > 0 } &&
            book.Authors.All(id => id > 0) &&
            book.Authors.Distinct().Count() == book.Authors.Count &&
            book.Cutters is { Count: > 0 }, () =>
        {
            RuleFor(book => book)
                .Must(book => BookValidator.HaveMatchingCuttersAndAuthors(book.Authors, book.Cutters))
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_CUTTER_AUTHOR_MISMATCH);
        });

        When(book => book.Genres is not null, () =>
        {
            RuleFor(book => book.Genres!)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRES_REQUIRED)
                .Must(genres => genres.Distinct().Count() == genres.Count)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRES_DUPLICATED);

            RuleForEach(book => book.Genres!)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_BOOK_GENRE_INVALID);
        });

        When(book => book.Copies is not null, () =>
        {
            BookValidator.ConfigureCopiesRules(RuleFor(book => book.Copies));
        });
    }
}
