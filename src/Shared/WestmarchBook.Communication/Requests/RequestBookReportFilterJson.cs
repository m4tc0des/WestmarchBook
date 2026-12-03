namespace WestmarchBook.Communication.Requests;

public class RequestBookReportFilterJson
{
    public int? AuthorId { get; set; }
    public int? PublisherId { get; set; }
    public int? GenreId { get; set; }
    public bool? IsActive { get; set; }
    public int? PublicationYear { get; set; }
    public int? ItemTypeId { get; set; }
    public int? LanguageId { get; set; }
}
