namespace WestmarchBook.Domain.Repositories.Language;

public interface ILanguageUpdateOnlyRepository
{
    Task<Entities.Language?> GetById(int languageId);
    void Update(Entities.Language language);
}
