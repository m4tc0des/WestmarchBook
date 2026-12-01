using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.ItemType;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.ItemType.GetById;

public class GetItemTypeByIdUseCase : IGetItemTypeByIdUseCase
{
    private readonly IItemTypeReadOnlyRepository _itemTypeReadRepository;

    public GetItemTypeByIdUseCase(IItemTypeReadOnlyRepository itemTypeReadRepository)
    {
        _itemTypeReadRepository = itemTypeReadRepository;
    }

    public async Task<ResponseItemTypeJson> Execute(int id)
    {
        var itemType = await _itemTypeReadRepository.GetById(id);
        if (itemType is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_ITEM_TYPE_NOT_FOUND);
        }

        return itemType.Adapt<ResponseItemTypeJson>();
    }
}
