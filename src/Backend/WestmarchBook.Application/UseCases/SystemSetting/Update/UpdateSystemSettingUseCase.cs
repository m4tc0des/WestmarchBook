using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.SystemSetting;
using WestmarchBook.Domain.Security;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.SystemSetting.Update;

public class UpdateSystemSettingUseCase : IUpdateSystemSettingUseCase
{
    private readonly ISystemSettingUpdateOnlyRepository _updateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecretProtector _secretProtector;

    public UpdateSystemSettingUseCase(
        ISystemSettingUpdateOnlyRepository updateRepository,
        IUnitOfWork unitOfWork,
        ISecretProtector secretProtector)
    {
        _updateRepository = updateRepository;
        _unitOfWork = unitOfWork;
        _secretProtector = secretProtector;
    }

    public async Task Execute(RequestUpdateSystemSettingJson request)
    {
        Validate(request);

        var setting = await _updateRepository.GetForUpdate();
        var shouldUpdateEmail = UpdateSystemSettingValidator.ShouldValidateEmailSettings(request);
        var shouldUpdateNotification = UpdateSystemSettingValidator.ShouldValidateNotificationSettings(request);
        var existingEncryptedPassword = setting?.SmtpPasswordEncrypted ?? string.Empty;

        if (shouldUpdateEmail
            && string.IsNullOrWhiteSpace(request.SmtpPassword)
            && string.IsNullOrWhiteSpace(existingEncryptedPassword))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_SMTP_PASSWORD_REQUIRED]);
        }

        if (setting is null)
        {
            setting = new Domain.Entities.SystemSetting
            {
                DefaultRentDays = request.DefaultRentDays,
                MaxBooksPerRent = request.MaxBooksPerRent
            };

            if (shouldUpdateEmail)
            {
                ApplyEmailSettings(setting, request, existingEncryptedPassword);
            }

            if (shouldUpdateNotification)
            {
                ApplyNotificationSettings(setting, request);
            }

            await _updateRepository.Add(setting);
        }
        else
        {
            setting.DefaultRentDays = request.DefaultRentDays;
            setting.MaxBooksPerRent = request.MaxBooksPerRent;

            if (shouldUpdateEmail)
            {
                ApplyEmailSettings(setting, request, existingEncryptedPassword);
            }

            if (shouldUpdateNotification)
            {
                ApplyNotificationSettings(setting, request);
            }

            _updateRepository.Update(setting);
        }

        await _unitOfWork.Commit();
    }

    private static void ApplyNotificationSettings(
        Domain.Entities.SystemSetting setting,
        RequestUpdateSystemSettingJson request)
    {
        setting.WhatsAppDueSoonTemplate = request.WhatsAppDueSoonTemplate?.Trim()
            ?? Domain.Entities.SystemSetting.DefaultWhatsAppDueSoonTemplateFallback;
        setting.WhatsAppOverdueTemplate = request.WhatsAppOverdueTemplate?.Trim()
            ?? Domain.Entities.SystemSetting.DefaultWhatsAppOverdueTemplateFallback;
    }

    private void ApplyEmailSettings(
        Domain.Entities.SystemSetting setting,
        RequestUpdateSystemSettingJson request,
        string existingEncryptedPassword)
    {
        setting.SmtpHost = request.SmtpHost?.Trim() ?? string.Empty;
        setting.SmtpPort = request.SmtpPort ?? Domain.Entities.SystemSetting.DefaultSmtpPortFallback;
        setting.SmtpUsername = request.SmtpUsername?.Trim() ?? string.Empty;
        setting.SmtpFromEmail = request.SmtpFromEmail?.Trim() ?? string.Empty;
        setting.SmtpFromName = request.SmtpFromName?.Trim() ?? Domain.Entities.SystemSetting.DefaultSmtpFromNameFallback;
        setting.SmtpPasswordEncrypted = string.IsNullOrWhiteSpace(request.SmtpPassword)
            ? existingEncryptedPassword
            : _secretProtector.Protect(request.SmtpPassword.Trim());
    }

    private static void Validate(RequestUpdateSystemSettingJson request)
    {
        var results = new UpdateSystemSettingValidator().Validate(request);

        if (results.IsValid == false)
        {
            var errorMessages = results.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
