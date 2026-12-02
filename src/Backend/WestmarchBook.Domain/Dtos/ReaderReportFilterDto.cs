using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Domain.Dtos;

public sealed record ReaderReportFilterDto
{
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
    public ReaderStatus? Status { get; init; }
    public StateUf? StateUf { get; init; }
    public string? City { get; init; }
    public string? FilterSummary { get; init; }
}
