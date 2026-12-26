using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Application.UseCases.Rent.GenerateReport;

public sealed record RentReportResult(byte[] PdfBytes, IReadOnlyList<byte[]> PageImages, int TotalItems);

public interface IGenerateRentReportUseCase
{
    Task<byte[]> Execute(RequestRentReportFilterJson? request = null);
    Task<RentReportResult> ExecuteWithPreview(RentReportFilterDto? filter = null);
}
