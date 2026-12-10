namespace WestmarchBook.Communication.Responses;

public class ResponseBookCopyJson
{
    public int Id { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? TomboNumber { get; set; }
    public bool IsAvailable { get; set; }
}
