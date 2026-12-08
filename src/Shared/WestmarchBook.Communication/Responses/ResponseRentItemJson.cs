using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Responses;

public class ResponseRentItemJson
{
    public int Id { get; set; }
    public int BookCopyId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? TomboNumber { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public RentStatus RentStatus { get; set; }
}
