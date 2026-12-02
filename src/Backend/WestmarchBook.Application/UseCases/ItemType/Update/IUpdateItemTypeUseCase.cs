using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.ItemType.Update;

public interface IUpdateItemTypeUseCase
{
    Task Execute(int id, RequestUpdateItemTypeJson request);
}
