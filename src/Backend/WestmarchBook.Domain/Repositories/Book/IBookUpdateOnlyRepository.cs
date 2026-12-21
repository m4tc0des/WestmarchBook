namespace WestmarchBook.Domain.Repositories.Book;

public interface IBookUpdateOnlyRepository
{
    Task<Entities.Book?> GetById(int bookId);
    void Update(Entities.Book book);
}
