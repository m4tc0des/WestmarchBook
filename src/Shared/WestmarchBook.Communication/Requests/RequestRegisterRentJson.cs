namespace WestmarchBook.Communication.Requests;

public class RequestRegisterRentJson
{
    public int ReaderId { get; set; }
    public IList<RequestRegisterRentItemJson> Items { get; set; } = [];
}
