using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.Publisher.Update;

public interface IUpdatePublisherUseCase
{
    Task Execute(int id, RequestUpdatePublisherJson request);
}
