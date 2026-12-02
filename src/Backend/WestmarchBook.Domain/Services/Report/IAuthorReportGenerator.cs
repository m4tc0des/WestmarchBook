using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Services.Report;

public interface IAuthorReportGenerator
{
    byte[] Generate(IList<Entities.Author> authors, AuthorReportFilterDto? filter = null);
    IReadOnlyList<byte[]> GeneratePreviewImages(IList<Entities.Author> authors, AuthorReportFilterDto? filter = null);
}
