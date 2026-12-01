using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Language;

public class LanguageValidator : AbstractValidator<RequestRegisterLanguageJson>
{
    public LanguageValidator()
    {
        RuleFor(language => language.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_LANGUAGE_NAME_REQUIRED)
            .MaximumLength(50)
            .WithMessage(ResourceMessagesException.VALIDATION_LANGUAGE_NAME_MAX_LENGTH);
    }
}
