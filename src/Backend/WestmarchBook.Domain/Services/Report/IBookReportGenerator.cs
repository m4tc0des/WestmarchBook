namespace WestmarchBook.Domain.Services.Report;

public interface IBookReportGenerator
{
    byte[] Generate(IList<Entities.Book> books);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Book> books);
}
