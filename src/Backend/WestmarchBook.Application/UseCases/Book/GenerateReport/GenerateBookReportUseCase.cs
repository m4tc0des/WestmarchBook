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

    public async Task<byte[]> Execute()
    {
        var books = await _bookReadOnlyRepository.GetAllActive();

        if (books.Count == 0)
        {
            return [];
        }

        return _bookReportGenerator.Generate(books);
    }

    public async Task<BookReportResult> ExecuteWithPreview()
    {
        var books = await _bookReadOnlyRepository.GetAllActive();

        if (books.Count == 0)
        {
            return new BookReportResult([], [], 0);
        }

        var pdfBytes = _bookReportGenerator.Generate(books);
        var pageImages = _bookReportGenerator.GeneratePreviewImages(books);

        return new BookReportResult(pdfBytes, pageImages, books.Count);
    }
}
