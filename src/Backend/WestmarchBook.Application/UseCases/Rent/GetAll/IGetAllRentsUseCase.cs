using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Rent.GetAll;

public interface IGetAllRentsUseCase
{
    Task<IList<ResponseRentJson>> Execute();
}
