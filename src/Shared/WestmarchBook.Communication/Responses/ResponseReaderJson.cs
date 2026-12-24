namespace WestmarchBook.Communication.Responses;

public class ResponseReaderJson
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? CpfNumber { get; set; }
    public string? RgNumber { get; set; }
    public ResponseAddressJson Address { get; set; } = new();
    public bool Active { get; set; } = true;
}
