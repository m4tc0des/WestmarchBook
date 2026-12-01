using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.ItemType.GetById;

public interface IGetItemTypeByIdUseCase
{
    Task<ResponseItemTypeJson> Execute(int id);
}
