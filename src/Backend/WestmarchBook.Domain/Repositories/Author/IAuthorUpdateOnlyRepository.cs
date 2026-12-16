namespace WestmarchBook.Domain.Repositories.Author;

public interface IAuthorUpdateOnlyRepository
{
    Task<Entities.Author?> GetById(int authorId);
    void Update(Entities.Author author);
}
