namespace WestmarchBook.Communication.Requests;

public class RequestFilterBookJson
{
    public string? SearchTerm { get; set; } = string.Empty;
    public int? GenreId { get; set; }
    public int? PublisherId { get; set; }
    public int? AuthorId { get; set; }
}
