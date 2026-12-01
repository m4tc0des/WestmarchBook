namespace WestmarchBook.Domain.Repositories.Language;

public interface ILanguageWriteOnlyRepository
{
    Task Add(Entities.Language language);
    Task<bool> DeleteById(int languageId);
}
