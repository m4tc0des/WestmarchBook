namespace WestmarchBook.Domain.Repositories.ItemType;

public interface IItemTypeUpdateOnlyRepository
{
    Task<Entities.ItemType?> GetById(int itemTypeId);
    void Update(Entities.ItemType itemType);
}
