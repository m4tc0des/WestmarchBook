using WestmarchBook.Domain.Repositories.ItemType;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.ItemType.DeleteById;

public class DeleteItemTypeByIdUseCase : IDeleteItemTypeByIdUseCase
{
    private readonly IItemTypeReadOnlyRepository _itemTypeReadRepository;
    private readonly IItemTypeWriteOnlyRepository _itemTypeWriteRepository;

    public DeleteItemTypeByIdUseCase(
        IItemTypeReadOnlyRepository itemTypeReadRepository,
        IItemTypeWriteOnlyRepository itemTypeWriteRepository)
    {
        _itemTypeReadRepository = itemTypeReadRepository;
        _itemTypeWriteRepository = itemTypeWriteRepository;
    }

    public async Task Execute(int id)
    {
        var itemType = await _itemTypeReadRepository.GetById(id);
        if (itemType is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_ITEM_TYPE_NOT_FOUND);
        }

        if (await _itemTypeReadRepository.HasBooksLinked(id))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ITEM_TYPE_HAS_LINKED_BOOKS]);
        }

        var deleted = await _itemTypeWriteRepository.DeleteById(id);
        if (deleted == false)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_ITEM_TYPE_NOT_FOUND);
        }
    }
}
