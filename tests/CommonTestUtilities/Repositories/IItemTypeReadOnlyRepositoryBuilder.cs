using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.ItemType;

namespace CommonTestUtilities.Repositories;

public class IItemTypeReadOnlyRepositoryBuilder
{
    private readonly Mock<IItemTypeReadOnlyRepository> _mock;

    public IItemTypeReadOnlyRepositoryBuilder()
    {
        _mock = new Mock<IItemTypeReadOnlyRepository>();
        _mock.Setup(repo => repo.ExistActiveItemTypeWithId(It.IsAny<int>())).ReturnsAsync(true);
    }

    public IItemTypeReadOnlyRepositoryBuilder ItemTypeNotFound(int itemTypeId)
    {
        _mock.Setup(repo => repo.ExistActiveItemTypeWithId(itemTypeId)).ReturnsAsync(false);
        return this;
    }

    public IItemTypeReadOnlyRepositoryBuilder GetById(ItemType? itemType)
    {
        if (itemType is not null)
        {
            _mock.Setup(repo => repo.GetById(itemType.Id)).ReturnsAsync(itemType);
        }

        return this;
    }

    public IItemTypeReadOnlyRepository Build() => _mock.Object;
}
