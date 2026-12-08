namespace WestmarchBook.Communication.Requests;

public class RequestRegisterRentItemJson
{
    public int BookCopyId { get; set; }
    public DateTime? ExpectedReturnDate { get; set; }
}
