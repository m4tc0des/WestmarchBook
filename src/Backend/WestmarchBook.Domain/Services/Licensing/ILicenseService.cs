namespace WestmarchBook.Domain.Services.Licensing;

public enum LicenseStatus
{
    TrialActive,
    PaidActive,
    Expired,
    ClockTampered
}

public sealed record LicenseEvaluationResult
{
    public LicenseStatus Status { get; init; }
    public bool IsAllowed { get; init; }
    public bool IsTrial { get; init; }
    public bool IsPaid { get; init; }
    public bool IsLifetime { get; init; }
    public bool ShowExpirationWarningPopup { get; init; }
    public int RemainingDays { get; init; }
    public DateTime ExpiresAtLocalDate { get; init; }
    public string InstallationId { get; init; } = string.Empty;
    public string ClientName { get; init; } = string.Empty;
    public string ErrorMessage { get; init; } = string.Empty;
}

public sealed record LicenseAnchorData(string InstallationId, DateTime TrialStartedAtUtc, DateTime LastSeenUtc);

public interface ILicenseAnchorStorage
{
    LicenseAnchorData? Read();
    void Write(LicenseAnchorData anchor);
}

public interface ILicenseService
{
    Task<LicenseEvaluationResult> EvaluateAsync(DateTime? utcNowOverride = null);
    Task<LicenseEvaluationResult> ActivateLicenseAsync(string licenseKey, DateTime? utcNowOverride = null);
}
