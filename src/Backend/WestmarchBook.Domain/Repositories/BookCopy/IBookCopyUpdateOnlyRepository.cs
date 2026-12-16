namespace WestmarchBook.Domain.Repositories.BookCopy;

public interface IBookCopyUpdateOnlyRepository
{
    Task<Entities.BookCopy?> GetById(int id);
    void Update(Entities.BookCopy bookCopy);
}
