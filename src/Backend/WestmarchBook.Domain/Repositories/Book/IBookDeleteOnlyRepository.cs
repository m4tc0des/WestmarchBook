namespace WestmarchBook.Domain.Repositories.Book;

public interface IBookDeleteOnlyRepository
{
    Task<bool> DeleteById(int bookId);
    Task<bool> InactiveById(int bookId);
}
