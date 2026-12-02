using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Services.Report;

public interface IReaderReportGenerator
{
    byte[] Generate(IList<Entities.Reader> readers, ReaderReportFilterDto? filter = null);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Reader> readers, ReaderReportFilterDto? filter = null);
}
