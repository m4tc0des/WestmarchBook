using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Services.Report;

public interface IBookReportGenerator
{
    byte[] Generate(IList<Entities.Book> books);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Book> books);
    byte[] Generate(IList<Entities.Book> books, BookReportFilterDto? filter);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Book> books, BookReportFilterDto? filter);
}
