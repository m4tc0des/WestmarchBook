namespace WestmarchBook.Domain.Repositories.Genre;

public interface IGenreReadOnlyRepository
{
    Task<bool> ExistActiveGenreWithName(string name);
    Task<bool> ExistActiveGenreWithName(string name, int excludeGenreId);
    Task<bool> ExistActiveGenresWithIds(IList<int> genreIds);
    Task<bool> HasBooksLinked(int genreId);
    Task<Entities.Genre?> GetById(int genreId);
    Task<IList<Entities.Genre>> GetAllActive();
}
