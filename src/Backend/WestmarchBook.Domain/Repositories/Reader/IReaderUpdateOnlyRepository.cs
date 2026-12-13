namespace WestmarchBook.Domain.Repositories.Reader;

public interface IReaderUpdateOnlyRepository
{
    void UpdateReader(Entities.Reader reader);
    Task<bool> SetActiveStatus(int readerId, bool isActive);
}
