namespace WestmarchBook.Communication.Responses;

public class ResponseBookCutterJson
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
