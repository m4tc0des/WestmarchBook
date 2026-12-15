using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Application.UseCases.Readers.GenerateReport;

public sealed record ReaderReportResult(byte[] PdfBytes, IReadOnlyList<byte[]> PageImages, int TotalReaders);

public interface IGenerateReaderReportUseCase
{
    Task<byte[]> Execute(RequestReaderReportFilterJson? request = null);
    Task<ReaderReportResult> ExecuteWithPreview(ReaderReportFilterDto? filter = null);
}
