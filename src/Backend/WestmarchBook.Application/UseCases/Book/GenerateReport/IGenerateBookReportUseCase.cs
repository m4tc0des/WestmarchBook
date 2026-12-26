using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Application.UseCases.Book.GenerateReport;

public sealed record BookReportResult(byte[] PdfBytes, IReadOnlyList<byte[]> PageImages, int TotalBooks);

public interface IGenerateBookReportUseCase
{
    Task<byte[]> Execute();
    Task<BookReportResult> ExecuteWithPreview();
    Task<byte[]> Execute(BookReportFilterDto filter);
    Task<BookReportResult> ExecuteWithPreview(BookReportFilterDto filter);
    Task<byte[]> Execute(RequestBookReportFilterJson? request);
}
