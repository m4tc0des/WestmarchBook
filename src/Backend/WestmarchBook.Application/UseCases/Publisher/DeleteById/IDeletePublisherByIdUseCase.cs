namespace WestmarchBook.Application.UseCases.Publisher.DeleteById;

public interface IDeletePublisherByIdUseCase
{
    Task Execute(int id);
}
