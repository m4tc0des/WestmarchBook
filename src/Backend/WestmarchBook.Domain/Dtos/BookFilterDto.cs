namespace WestmarchBook.Domain.Dtos;

public record BookFilterDto()
{
    public string? SearchTerm { get; init; } = string.Empty;
    public int? GenreId { get; init; }
    public int? PublisherId { get; set; }
    public int? AuthorId { get; set; }
}
