namespace WestmarchBook.Communication.Requests;

public class RequestRegisterReaderJson
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? RgNumber { get; set; }
    public string? CpfNumber { get; set; }
    public RequestAddressJson Address { get; set; } = new();
}
