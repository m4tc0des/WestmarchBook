namespace WestmarchBook.Domain.Dtos;

public sealed record AuthorReportFilterDto
{
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
    public bool? HasLinkedBooks { get; init; }
    public int? GenreId { get; init; }
    public int? PublisherId { get; init; }
    public string? FilterSummary { get; init; }
}
