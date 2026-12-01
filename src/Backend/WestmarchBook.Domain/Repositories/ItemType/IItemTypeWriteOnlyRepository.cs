namespace WestmarchBook.Domain.Repositories.ItemType;

public interface IItemTypeWriteOnlyRepository
{
    Task Add(Entities.ItemType itemType);
    Task<bool> DeleteById(int itemTypeId);
}
