using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.ItemType.GetAll;

public interface IGetAllItemTypesUseCase
{
    Task<IList<ResponseItemTypeJson>> Execute();
}
