using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Services.Report;

public interface IRentReportGenerator
{
    byte[] Generate(IList<Entities.Rent> rents, RentReportFilterDto? filter = null);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Rent> rents, RentReportFilterDto? filter = null);
}
