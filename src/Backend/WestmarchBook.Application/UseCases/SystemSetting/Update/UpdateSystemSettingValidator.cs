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

        When(ShouldValidateEmailSettings, () =>
        {
            RuleFor(setting => setting.SmtpHost)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_HOST_REQUIRED);

            RuleFor(setting => setting.SmtpPort)
                .Must(port => port is >= 1 and <= 65535)
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_PORT_INVALID);

            RuleFor(setting => setting.SmtpUsername)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_USERNAME_REQUIRED);

            RuleFor(setting => setting.SmtpFromEmail)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_FROM_EMAIL_REQUIRED)
                .EmailAddress()
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_FROM_EMAIL_INVALID);

            RuleFor(setting => setting.SmtpFromName)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_SMTP_FROM_NAME_REQUIRED);
        });

        When(ShouldValidateNotificationSettings, () =>
        {
            RuleFor(setting => setting.WhatsAppDueSoonTemplate)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_WHATSAPP_DUE_SOON_TEMPLATE_REQUIRED);

            RuleFor(setting => setting.WhatsAppOverdueTemplate)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_WHATSAPP_OVERDUE_TEMPLATE_REQUIRED);
        });
    }

    public static bool ShouldValidateEmailSettings(RequestUpdateSystemSettingJson request)
    {
        return request.UpdateEmailSettings
            || !string.IsNullOrWhiteSpace(request.SmtpHost)
            || !string.IsNullOrWhiteSpace(request.SmtpUsername)
            || !string.IsNullOrWhiteSpace(request.SmtpPassword)
            || !string.IsNullOrWhiteSpace(request.SmtpFromEmail);
    }

    public static bool ShouldValidateNotificationSettings(RequestUpdateSystemSettingJson request)
    {
        return request.UpdateNotificationSettings
            || !string.IsNullOrWhiteSpace(request.WhatsAppDueSoonTemplate)
            || !string.IsNullOrWhiteSpace(request.WhatsAppOverdueTemplate);
    }
}
