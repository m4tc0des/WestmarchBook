namespace WestmarchBook.Communication.Requests;

public class RequestBookCopyJson
{
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? TomboNumber { get; set; }
}
