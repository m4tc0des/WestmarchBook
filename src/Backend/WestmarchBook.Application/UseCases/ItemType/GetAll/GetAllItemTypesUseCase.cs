using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.ItemType;

namespace WestmarchBook.Application.UseCases.ItemType.GetAll;

public class GetAllItemTypesUseCase : IGetAllItemTypesUseCase
{
    private readonly IItemTypeReadOnlyRepository _itemTypeReadRepository;

    public GetAllItemTypesUseCase(IItemTypeReadOnlyRepository itemTypeReadRepository)
    {
        _itemTypeReadRepository = itemTypeReadRepository;
    }

    public async Task<IList<ResponseItemTypeJson>> Execute()
    {
        var itemTypes = await _itemTypeReadRepository.GetAllActive();
        return itemTypes.Adapt<IList<ResponseItemTypeJson>>();
    }
}
