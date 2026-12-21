using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Publisher.GetById;

public interface IGetPublisherByIdUseCase
{
    Task<ResponsePublisherJson> Execute(int id);
}
