namespace WestmarchBook.Communication.Requests;

public class RequestUpdateSystemSettingJson
{
    public int DefaultRentDays { get; set; }
    public int MaxBooksPerRent { get; set; }
    public bool UpdateEmailSettings { get; set; }
    public string? SmtpHost { get; set; }
    public int? SmtpPort { get; set; }
    public string? SmtpUsername { get; set; }
    public string? SmtpPassword { get; set; }
    public string? SmtpFromEmail { get; set; }
    public string? SmtpFromName { get; set; }
    public bool UpdateNotificationSettings { get; set; }
    public string? WhatsAppDueSoonTemplate { get; set; }
    public string? WhatsAppOverdueTemplate { get; set; }
}
