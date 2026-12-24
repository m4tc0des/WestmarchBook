namespace WestmarchBook.Communication.Responses;

public class ResponseSystemSettingJson
{
    public int DefaultRentDays { get; set; }
    public int MaxBooksPerRent { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string SmtpUsername { get; set; } = string.Empty;
    public string SmtpFromEmail { get; set; } = string.Empty;
    public string SmtpFromName { get; set; } = "Filarmônica 30 de Junho";
    public bool HasSmtpPassword { get; set; }
    public string WhatsAppDueSoonTemplate { get; set; } = string.Empty;
    public string WhatsAppOverdueTemplate { get; set; } = string.Empty;
}
