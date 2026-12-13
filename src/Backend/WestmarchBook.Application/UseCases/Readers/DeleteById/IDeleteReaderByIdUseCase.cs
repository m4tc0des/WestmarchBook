namespace WestmarchBook.Application.UseCases.Readers.DeleteById;

public interface IDeleteReaderByIdUseCase
{
    Task Execute(int id);
}
