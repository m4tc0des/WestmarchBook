using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Application.UseCases.Author.GenerateReport;

public sealed record AuthorReportResult(byte[] PdfBytes, IReadOnlyList<byte[]> PageImages, int TotalAuthors);

public interface IGenerateAuthorReportUseCase
{
    Task<byte[]> Execute(RequestAuthorReportFilterJson? request = null);
    Task<AuthorReportResult> ExecuteWithPreview(AuthorReportFilterDto? filter = null);
}
