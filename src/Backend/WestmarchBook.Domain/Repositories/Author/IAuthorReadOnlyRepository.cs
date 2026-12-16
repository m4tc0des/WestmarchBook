using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Repositories.Author;

public interface IAuthorReadOnlyRepository
{
    Task<bool> ExistActiveAuthorWithName(string name);
    Task<bool> ExistActiveAuthorWithName(string name, int excludeAuthorId);
    Task<bool> ExistActiveAuthorsWithIds(IList<int> authorIds);
    Task<bool> HasBooksLinked(int authorId);
    Task<Entities.Author?> GetById(int authorId);
    Task<IList<Entities.Author>> GetAllActive();
    Task<IList<Entities.Author>> FilterForReport(AuthorReportFilterDto filter);
}
