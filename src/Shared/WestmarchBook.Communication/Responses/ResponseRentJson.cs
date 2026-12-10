namespace WestmarchBook.Communication.Responses;

public class ResponseRentJson
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public string ReaderName { get; set; } = string.Empty;
    public DateTime RentDate { get; set; }
    public IList<ResponseRentItemJson> Items { get; set; } = [];
}
