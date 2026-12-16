namespace WestmarchBook.Domain.Repositories.Publisher;

public interface IPublisherUpdateOnlyRepository
{
    Task<Entities.Publisher?> GetById(int publisherId);
    void Update(Entities.Publisher publisher);
}
