using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.SystemSetting.Update;

public class UpdateSystemSettingValidator : AbstractValidator<RequestUpdateSystemSettingJson>
{
    public UpdateSystemSettingValidator()
    {
        RuleFor(setting => setting.DefaultRentDays)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_SYSTEM_SETTING_DEFAULT_RENT_DAYS_INVALID);

        RuleFor(setting => setting.MaxBooksPerRent)
            .GreaterThan(0)
            .WithMessage(ResourceMessagesException.VALIDATION_SYSTEM_SETTING_MAX_BOOKS_PER_RENT_INVALID);
    }
}
