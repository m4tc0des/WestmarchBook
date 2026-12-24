namespace WestmarchBook.Domain.Entities;

public class SystemSetting : EntityBase
{
    public const int DefaultRentDaysFallback = 15;
    public const int DefaultMaxBooksPerRentFallback = 5;
    public const int DefaultSmtpPortFallback = 587;
    public const int DefaultTrialDays = 15;
    public const int LicenseExpiringSoonWarningDays = 30;
    public const string DefaultSmtpFromNameFallback = "Filarmônica 30 de Junho";
    public const string DefaultWhatsAppDueSoonTemplateFallback =
        "Olá, {Leitor}! Tudo bem? Passando para lembrar que seu empréstimo na Biblioteca Comunitária Filarmônica 30 de Junho ({Livros}, retirado em {DataEmprestimo}) está próximo ao vencimento ({DataPrevista}). Aguardamos sua visita até essa data para a entrega!";
    public const string DefaultWhatsAppOverdueTemplateFallback =
        "Olá, {Leitor}! Tudo bem? Consta em aberto na Biblioteca Comunitária Filarmônica 30 de Junho o empréstimo de {Livros}, realizado em {DataEmprestimo}, cuja devolução estava prevista para {DataPrevista}. Pedimos a gentileza de comparecer à Filarmônica assim que possível para realizar a devolução.";

    public int DefaultRentDays { get; set; }
    public int MaxBooksPerRent { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = DefaultSmtpPortFallback;
    public string SmtpUsername { get; set; } = string.Empty;
    public string SmtpPasswordEncrypted { get; set; } = string.Empty;
    public string SmtpFromEmail { get; set; } = string.Empty;
    public string SmtpFromName { get; set; } = DefaultSmtpFromNameFallback;
    public string WhatsAppDueSoonTemplate { get; set; } = DefaultWhatsAppDueSoonTemplateFallback;
    public string WhatsAppOverdueTemplate { get; set; } = DefaultWhatsAppOverdueTemplateFallback;
    public string InstallationId { get; set; } = string.Empty;
    public DateTime? LicenseTrialStartedAtUtc { get; set; }
    public DateTime? LicenseLastSeenUtc { get; set; }
    public string LicenseKey { get; set; } = string.Empty;
}
