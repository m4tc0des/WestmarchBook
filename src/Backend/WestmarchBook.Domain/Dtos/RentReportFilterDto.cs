namespace WestmarchBook.Domain.Dtos;

public enum RentReportMode
{
    All = 0,
    Open = 1,
    Returned = 2
}

public sealed record RentReportFilterDto
{
    public RentReportMode Mode { get; init; } = RentReportMode.All;
    public int? ReaderId { get; init; }
    public int? BookId { get; init; }
    public bool OnlyOverdue { get; init; }
    public string? FilterSummary { get; init; }
}
