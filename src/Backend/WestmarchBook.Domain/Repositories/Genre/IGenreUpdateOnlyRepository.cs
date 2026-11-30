namespace WestmarchBook.Domain.Repositories.Genre;

public interface IGenreUpdateOnlyRepository
{
    Task<Entities.Genre?> GetById(long genreId);
    void Update(Entities.Genre genre);
}
