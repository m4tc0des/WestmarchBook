namespace WestmarchBook.Communication.Requests;

public class RequestAuthorReportFilterJson
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public bool? HasLinkedBooks { get; set; }
    public int? GenreId { get; set; }
    public int? PublisherId { get; set; }
}
