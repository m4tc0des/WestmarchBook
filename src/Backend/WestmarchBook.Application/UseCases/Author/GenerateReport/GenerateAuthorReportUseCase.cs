using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Repositories.Author;
using WestmarchBook.Domain.Services.Report;

namespace WestmarchBook.Application.UseCases.Author.GenerateReport;

public class GenerateAuthorReportUseCase : IGenerateAuthorReportUseCase
{
    private readonly IAuthorReadOnlyRepository _authorReadOnlyRepository;
    private readonly IAuthorReportGenerator _authorReportGenerator;

    public GenerateAuthorReportUseCase(
        IAuthorReadOnlyRepository authorReadOnlyRepository,
        IAuthorReportGenerator authorReportGenerator)
    {
        _authorReadOnlyRepository = authorReadOnlyRepository;
        _authorReportGenerator = authorReportGenerator;
    }

    public async Task<byte[]> Execute(RequestAuthorReportFilterJson? request = null)
    {
        var filter = MapFilter(request);
        var authors = await _authorReadOnlyRepository.FilterForReport(filter);

        return authors.Count == 0
            ? []
            : _authorReportGenerator.Generate(authors, filter);
    }

    public async Task<AuthorReportResult> ExecuteWithPreview(AuthorReportFilterDto? filter = null)
    {
        var appliedFilter = filter ?? new AuthorReportFilterDto();
        var authors = await _authorReadOnlyRepository.FilterForReport(appliedFilter);

        if (authors.Count == 0)
        {
            return new AuthorReportResult([], [], 0);
        }

        var pdfBytes = _authorReportGenerator.Generate(authors, appliedFilter);
        var pageImages = _authorReportGenerator.GeneratePreviewImages(authors, appliedFilter);

        return new AuthorReportResult(pdfBytes, pageImages, authors.Count);
    }

    private static AuthorReportFilterDto MapFilter(RequestAuthorReportFilterJson? request)
    {
        if (request is null)
        {
            return new AuthorReportFilterDto();
        }

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm)) parts.Add($"Busca: \"{request.SearchTerm.Trim()}\"");
        if (request.IsActive.HasValue) parts.Add($"Status: {(request.IsActive.Value ? "Ativos" : "Inativos")}");
        if (request.HasLinkedBooks.HasValue) parts.Add($"Obras: {(request.HasLinkedBooks.Value ? "Com obras vinculadas" : "Sem obras")}");
        if (request.PublisherId.HasValue) parts.Add($"Editora #{request.PublisherId.Value:0000}");
        if (request.GenreId.HasValue) parts.Add($"Gênero #{request.GenreId.Value:0000}");

        return new AuthorReportFilterDto
        {
            SearchTerm = string.IsNullOrWhiteSpace(request.SearchTerm) ? null : request.SearchTerm.Trim(),
            IsActive = request.IsActive,
            HasLinkedBooks = request.HasLinkedBooks,
            GenreId = request.GenreId,
            PublisherId = request.PublisherId,
            FilterSummary = parts.Count > 0 ? string.Join("  |  ", parts) : null
        };
    }
}
