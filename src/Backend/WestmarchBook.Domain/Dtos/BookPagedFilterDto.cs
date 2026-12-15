namespace WestmarchBook.Domain.Dtos;

public enum BookSearchField
{
    Title,
    Id,
    Author,
    Publisher,
    Genre,
    Isbn,
    Cdd,
    RegistrationNumber,
    AllForRent
}

public record BookPagedFilterDto
{
    public string? SearchTerm { get; init; }
    public BookSearchField SearchField { get; init; } = BookSearchField.Title;
    public int? GenreId { get; init; }
    public int? ItemTypeId { get; init; }
    public int? LanguageId { get; init; }
    public bool OnlyAvailableCopies { get; init; }
    public bool? IsActive { get; init; } = true;
    public string SortColumn { get; init; } = "Id";
    public bool SortAscending { get; init; } = true;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public record PagedResultDto<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => TotalCount <= 0 || PageSize <= 0
        ? 1
        : (int)Math.Ceiling((double)TotalCount / PageSize);
}
