using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Repositories.Book;

public interface IBookReadOnlyRepository
{
    Task<bool> ExistActiveBookWithTitle(string title);
    Task<bool> ExistActiveBookWithTitle(string title, int bookId);
    Task<bool> ExistActiveBookWithIsbn(string isbn);
    Task<bool> ExistActiveBookWithIsbn(string isbn, int bookId);
    Task<Entities.Book?> GetById(int bookId);
    Task<int> GetLastBookId();
    Task<int> CountActiveBooks();
    Task<PagedResultDto<Entities.Book>> GetPagedActiveBooks(BookPagedFilterDto filter);
    Task<Entities.BookCopy?> GetActiveBookCopyByRegistrationNumber(string registrationNumber);
    Task<bool> ExistBookCopyWithRegistrationNumber(string registrationNumber);
    Task<bool> ExistBookCopyWithRegistrationNumber(string registrationNumber, int excludeBookId);
    Task<IList<Entities.Book>> GetAllActive();
    Task<IList<Entities.Book>> FilterForReport(BookReportFilterDto filter);
    Task<IList<BookSummaryDto>> FilterBooks(BookFilterDto filter);
}
