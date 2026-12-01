namespace WestmarchBook.Domain.Repositories.ItemType;

public interface IItemTypeReadOnlyRepository
{
    Task<bool> ExistActiveItemTypeWithName(string name);
    Task<bool> ExistActiveItemTypeWithName(string name, int excludeItemTypeId);
    Task<bool> ExistActiveItemTypeWithId(int itemTypeId);
    Task<bool> HasBooksLinked(int itemTypeId);
    Task<Entities.ItemType?> GetById(int itemTypeId);
    Task<IList<Entities.ItemType>> GetAllActive();
}
