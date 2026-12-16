namespace WestmarchBook.Domain.Repositories.Publisher;

public interface IPublisherReadOnlyRepository
{
    Task<bool> ExistActivePublisherWithName(string name);
    Task<bool> ExistActivePublisherWithName(string name, int excludePublisherId);
    Task<bool> ExistActivePublisherWithId(int publisherId);
    Task<bool> HasBooksLinked(int publisherId);
    Task<Entities.Publisher?> GetById(int publisherId);
    Task<IList<Entities.Publisher>> GetAllActive();
}
