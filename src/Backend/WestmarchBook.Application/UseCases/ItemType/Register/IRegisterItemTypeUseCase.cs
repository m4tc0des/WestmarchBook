using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.ItemType.Register;

public interface IRegisterItemTypeUseCase
{
    Task<ResponseRegisterItemTypeJson> Execute(RequestRegisterItemTypeJson request);
}
