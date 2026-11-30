namespace WestmarchBook.Application.UseCases.Book.GenerateReport;

public sealed record BookReportResult(byte[] PdfBytes, IReadOnlyList<byte[]> PageImages, int TotalBooks);

public interface IGenerateBookReportUseCase
{
    Task<byte[]> Execute();
    Task<BookReportResult> ExecuteWithPreview();
}
