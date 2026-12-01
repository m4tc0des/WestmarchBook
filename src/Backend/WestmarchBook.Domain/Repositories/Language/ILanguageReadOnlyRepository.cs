namespace WestmarchBook.Domain.Repositories.Language;

public interface ILanguageReadOnlyRepository
{
    Task<bool> ExistActiveLanguageWithName(string name);
    Task<bool> ExistActiveLanguageWithName(string name, int excludeLanguageId);
    Task<bool> ExistActiveLanguageWithId(int languageId);
    Task<bool> HasBooksLinked(int languageId);
    Task<Entities.Language?> GetById(int languageId);
    Task<IList<Entities.Language>> GetAllActive();
}
