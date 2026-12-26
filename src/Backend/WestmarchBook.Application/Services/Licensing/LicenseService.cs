using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.SystemSetting;
using WestmarchBook.Domain.Services.Licensing;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.Services.Licensing;

public sealed class LicenseService : ILicenseService
{
    private static readonly TimeSpan ClockRollbackTolerance = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan LastSeenPersistInterval = TimeSpan.FromHours(1);

    private readonly ISystemSettingUpdateOnlyRepository _systemSettingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILicenseAnchorStorage? _anchorStorage;
    private readonly string? _publicKeySpkiBase64;

    public LicenseService(
        ISystemSettingUpdateOnlyRepository systemSettingRepository,
        IUnitOfWork unitOfWork,
        ILicenseAnchorStorage? anchorStorage = null,
        string? publicKeySpkiBase64 = null)
    {
        _systemSettingRepository = systemSettingRepository;
        _unitOfWork = unitOfWork;
        _anchorStorage = anchorStorage;
        _publicKeySpkiBase64 = publicKeySpkiBase64;
    }

    public async Task<LicenseEvaluationResult> EvaluateAsync(DateTime? utcNowOverride = null)
    {
        var nowUtc = utcNowOverride ?? DateTime.UtcNow;
        var anchor = _anchorStorage?.Read();
        var setting = await _systemSettingRepository.GetForUpdate();

        var needsAdd = false;
        var dirty = false;

        if (setting is null)
        {
            setting = new Domain.Entities.SystemSetting
            {
                DefaultRentDays = Domain.Entities.SystemSetting.DefaultRentDaysFallback,
                MaxBooksPerRent = Domain.Entities.SystemSetting.DefaultMaxBooksPerRentFallback
            };
            needsAdd = true;
        }

        if (string.IsNullOrWhiteSpace(setting.InstallationId))
        {
            setting.InstallationId = !string.IsNullOrWhiteSpace(anchor?.InstallationId)
                ? anchor.InstallationId
                : LicenseTokenHelper.GenerateInstallationId();
            dirty = true;
        }

        if (!setting.LicenseTrialStartedAtUtc.HasValue)
        {
            setting.LicenseTrialStartedAtUtc = anchor is not null && anchor.TrialStartedAtUtc <= nowUtc.AddMinutes(10)
                ? anchor.TrialStartedAtUtc
                : nowUtc;
            dirty = true;
        }

        var effectiveTrialStartUtc = setting.LicenseTrialStartedAtUtc.Value;
        if (anchor is not null
            && string.Equals(anchor.InstallationId, setting.InstallationId, StringComparison.OrdinalIgnoreCase)
            && anchor.TrialStartedAtUtc < effectiveTrialStartUtc)
        {
            effectiveTrialStartUtc = anchor.TrialStartedAtUtc;
            setting.LicenseTrialStartedAtUtc = effectiveTrialStartUtc;
            dirty = true;
        }

        var lastSeenUtc = setting.LicenseLastSeenUtc;
        if (anchor is not null
            && string.Equals(anchor.InstallationId, setting.InstallationId, StringComparison.OrdinalIgnoreCase)
            && (!lastSeenUtc.HasValue || anchor.LastSeenUtc > lastSeenUtc.Value))
        {
            lastSeenUtc = anchor.LastSeenUtc;
        }

        var isClockTampered = (lastSeenUtc.HasValue && nowUtc < lastSeenUtc.Value - ClockRollbackTolerance)
            || effectiveTrialStartUtc > nowUtc.AddMinutes(10);

        if (isClockTampered)
        {
            await PersistIfNeededAsync(setting, needsAdd, dirty);
            return new LicenseEvaluationResult
            {
                Status = LicenseStatus.ClockTampered,
                IsAllowed = false,
                InstallationId = setting.InstallationId,
                ErrorMessage = ResourceMessagesException.LICENSE_CLOCK_TAMPERED
            };
        }

        if (!setting.LicenseLastSeenUtc.HasValue || (nowUtc - setting.LicenseLastSeenUtc.Value) >= LastSeenPersistInterval)
        {
            setting.LicenseLastSeenUtc = nowUtc;
            dirty = true;
        }

        await PersistIfNeededAsync(setting, needsAdd, dirty);
        _anchorStorage?.Write(new LicenseAnchorData(setting.InstallationId, effectiveTrialStartUtc, nowUtc));

        var todayLocal = nowUtc.ToLocalTime().Date;

        if (!string.IsNullOrWhiteSpace(setting.LicenseKey))
        {
            if (!LicenseTokenHelper.TryVerifyToken(setting.LicenseKey, out var payload, _publicKeySpkiBase64)
                || payload is null
                || !MatchesInstallation(payload, setting.InstallationId))
            {
                return new LicenseEvaluationResult
                {
                    Status = LicenseStatus.Expired,
                    IsAllowed = false,
                    IsPaid = true,
                    InstallationId = setting.InstallationId,
                    ErrorMessage = ResourceMessagesException.LICENSE_KEY_INVALID
                };
            }

            if (payload.IsLifetime)
            {
                return new LicenseEvaluationResult
                {
                    Status = LicenseStatus.PaidActive,
                    IsAllowed = true,
                    IsPaid = true,
                    IsLifetime = true,
                    RemainingDays = int.MaxValue,
                    ShowExpirationWarningPopup = false,
                    ExpiresAtLocalDate = DateTime.MaxValue.Date,
                    InstallationId = setting.InstallationId,
                    ClientName = payload.ClientName
                };
            }

            var expiresLocalDate = payload.ExpiresAtUtc.ToLocalTime().Date;
            var remainingDays = (expiresLocalDate - todayLocal).Days;
            if (remainingDays < 0)
            {
                return new LicenseEvaluationResult
                {
                    Status = LicenseStatus.Expired,
                    IsAllowed = false,
                    IsPaid = true,
                    RemainingDays = 0,
                    ExpiresAtLocalDate = expiresLocalDate,
                    InstallationId = setting.InstallationId,
                    ClientName = payload.ClientName,
                    ErrorMessage = ResourceMessagesException.LICENSE_EXPIRED_CONTACT
                };
            }

            return new LicenseEvaluationResult
            {
                Status = LicenseStatus.PaidActive,
                IsAllowed = true,
                IsPaid = true,
                RemainingDays = remainingDays,
                ShowExpirationWarningPopup = remainingDays <= Domain.Entities.SystemSetting.LicenseExpiringSoonWarningDays,
                ExpiresAtLocalDate = expiresLocalDate,
                InstallationId = setting.InstallationId,
                ClientName = payload.ClientName
            };
        }

        var trialExpiresLocalDate = effectiveTrialStartUtc.ToLocalTime().Date.AddDays(Domain.Entities.SystemSetting.DefaultTrialDays);
        var trialRemainingDays = (trialExpiresLocalDate - todayLocal).Days;
        if (trialRemainingDays < 0)
        {
            return new LicenseEvaluationResult
            {
                Status = LicenseStatus.Expired,
                IsAllowed = false,
                IsTrial = true,
                RemainingDays = 0,
                ExpiresAtLocalDate = trialExpiresLocalDate,
                InstallationId = setting.InstallationId,
                ErrorMessage = ResourceMessagesException.LICENSE_EXPIRED_CONTACT
            };
        }

        return new LicenseEvaluationResult
        {
            Status = LicenseStatus.TrialActive,
            IsAllowed = true,
            IsTrial = true,
            RemainingDays = trialRemainingDays,
            ExpiresAtLocalDate = trialExpiresLocalDate,
            InstallationId = setting.InstallationId
        };
    }

    public async Task<LicenseEvaluationResult> ActivateLicenseAsync(string licenseKey, DateTime? utcNowOverride = null)
    {
        var token = LicenseTokenHelper.ExtractToken(licenseKey);
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.LICENSE_KEY_REQUIRED]);
        }

        if (!LicenseTokenHelper.TryVerifyToken(token, out var payload, _publicKeySpkiBase64) || payload is null)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.LICENSE_KEY_INVALID]);
        }

        var nowUtc = utcNowOverride ?? DateTime.UtcNow;
        var setting = await _systemSettingRepository.GetForUpdate();
        var needsAdd = false;

        if (setting is null)
        {
            setting = new Domain.Entities.SystemSetting
            {
                DefaultRentDays = Domain.Entities.SystemSetting.DefaultRentDaysFallback,
                MaxBooksPerRent = Domain.Entities.SystemSetting.DefaultMaxBooksPerRentFallback,
                InstallationId = LicenseTokenHelper.GenerateInstallationId(),
                LicenseTrialStartedAtUtc = nowUtc
            };
            needsAdd = true;
        }
        else if (string.IsNullOrWhiteSpace(setting.InstallationId))
        {
            setting.InstallationId = LicenseTokenHelper.GenerateInstallationId();
        }

        if (!MatchesInstallation(payload, setting.InstallationId))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.LICENSE_KEY_WRONG_INSTALLATION]);
        }

        if (!payload.IsLifetime)
        {
            var expiresLocalDate = payload.ExpiresAtUtc.ToLocalTime().Date;
            if (expiresLocalDate < nowUtc.ToLocalTime().Date)
            {
                throw new ErrorOnValidationException([ResourceMessagesException.LICENSE_KEY_EXPIRED]);
            }
        }

        setting.LicenseKey = token;
        setting.LicenseLastSeenUtc = nowUtc;
        if (!setting.LicenseTrialStartedAtUtc.HasValue)
        {
            setting.LicenseTrialStartedAtUtc = nowUtc;
        }

        await PersistIfNeededAsync(setting, needsAdd, dirty: true);
        _anchorStorage?.Write(new LicenseAnchorData(setting.InstallationId, setting.LicenseTrialStartedAtUtc.Value, nowUtc));

        return await EvaluateAsync(nowUtc);
    }

    private static bool MatchesInstallation(LicenseTokenPayload payload, string installationId)
    {
        if (payload.IsLifetime && string.Equals(payload.InstallationId, "*", StringComparison.Ordinal))
            return true;

        return string.Equals(payload.InstallationId, installationId, StringComparison.OrdinalIgnoreCase);
    }

    private async Task PersistIfNeededAsync(Domain.Entities.SystemSetting setting, bool needsAdd, bool dirty)
    {
        if (needsAdd)
        {
            await _systemSettingRepository.Add(setting);
            await _unitOfWork.Commit();
        }
        else if (dirty)
        {
            _systemSettingRepository.Update(setting);
            await _unitOfWork.Commit();
        }
    }
}
