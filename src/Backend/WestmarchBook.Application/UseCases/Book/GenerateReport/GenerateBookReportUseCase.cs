using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Repositories.Book;
using WestmarchBook.Domain.Services.Report;

namespace WestmarchBook.Application.UseCases.Book.GenerateReport;

public class GenerateBookReportUseCase : IGenerateBookReportUseCase
{
    private readonly IBookReadOnlyRepository _bookReadOnlyRepository;
    private readonly IBookReportGenerator _bookReportGenerator;

    public GenerateBookReportUseCase(IBookReadOnlyRepository bookReadOnlyRepository, IBookReportGenerator bookReportGenerator)
    {
        _bookReadOnlyRepository = bookReadOnlyRepository;
        _bookReportGenerator = bookReportGenerator;
    }

    public Task<byte[]> Execute() => ExecuteInternal(null);

    public Task<BookReportResult> ExecuteWithPreview() => ExecuteWithPreviewInternal(null);

    public Task<byte[]> Execute(BookReportFilterDto filter) => ExecuteInternal(filter);

    public Task<BookReportResult> ExecuteWithPreview(BookReportFilterDto filter) => ExecuteWithPreviewInternal(filter);

    public Task<byte[]> Execute(RequestBookReportFilterJson? request)
    {
        if (request is null ||
            (request.AuthorId is null &&
             request.PublisherId is null &&
             request.GenreId is null &&
             request.IsActive is null &&
             request.PublicationYear is null &&
             request.ItemTypeId is null &&
             request.LanguageId is null))
        {
            return ExecuteInternal(null);
        }

        var parts = new List<string>();
        if (request.IsActive.HasValue) parts.Add($"Status: {(request.IsActive.Value ? "Ativos" : "Inativos")}");
        if (request.AuthorId.HasValue) parts.Add($"Autor #{request.AuthorId.Value:0000}");
        if (request.PublisherId.HasValue) parts.Add($"Editora #{request.PublisherId.Value:0000}");
        if (request.GenreId.HasValue) parts.Add($"Gênero #{request.GenreId.Value:0000}");
        if (request.PublicationYear.HasValue) parts.Add($"Ano: {request.PublicationYear.Value}");
        if (request.ItemTypeId.HasValue) parts.Add($"Tipo #{request.ItemTypeId.Value:0000}");
        if (request.LanguageId.HasValue) parts.Add($"Idioma #{request.LanguageId.Value:0000}");

        return ExecuteInternal(new BookReportFilterDto
        {
            AuthorId = request.AuthorId,
            PublisherId = request.PublisherId,
            GenreId = request.GenreId,
            IsActive = request.IsActive,
            PublicationYear = request.PublicationYear,
            ItemTypeId = request.ItemTypeId,
            LanguageId = request.LanguageId,
            FilterSummary = string.Join("  |  ", parts)
        });
    }

    private async Task<byte[]> ExecuteInternal(BookReportFilterDto? filter)
    {
        var books = filter is null
            ? await _bookReadOnlyRepository.GetAllActive()
            : await _bookReadOnlyRepository.FilterForReport(filter);

        if (books.Count == 0)
        {
            return [];
        }

        return filter is null
            ? _bookReportGenerator.Generate(books)
            : _bookReportGenerator.Generate(books, filter);
    }

    private async Task<BookReportResult> ExecuteWithPreviewInternal(BookReportFilterDto? filter)
    {
        var books = filter is null
            ? await _bookReadOnlyRepository.GetAllActive()
            : await _bookReadOnlyRepository.FilterForReport(filter);

        if (books.Count == 0)
        {
            return new BookReportResult([], [], 0);
        }

        var pdfBytes = filter is null
            ? _bookReportGenerator.Generate(books)
            : _bookReportGenerator.Generate(books, filter);

        var pageImages = filter is null
            ? _bookReportGenerator.GeneratePreviewImages(books)
            : _bookReportGenerator.GeneratePreviewImages(books, filter);

        return new BookReportResult(pdfBytes, pageImages, books.Count);
    }
}
