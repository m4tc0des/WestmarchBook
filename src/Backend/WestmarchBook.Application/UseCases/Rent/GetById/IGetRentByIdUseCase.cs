using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Rent.GetById;

public interface IGetRentByIdUseCase
{
    Task<ResponseRentJson> Execute(int rentId);
}
