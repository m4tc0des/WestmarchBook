namespace WestmarchBook.Domain.Dtos;

public sealed record BookReportFilterDto
{
    public int? AuthorId { get; init; }
    public int? PublisherId { get; init; }
    public int? GenreId { get; init; }
    public bool? IsActive { get; init; }
    public int? PublicationYear { get; init; }
    public int? ItemTypeId { get; init; }
    public int? LanguageId { get; init; }
    public string? FilterSummary { get; init; }
}
