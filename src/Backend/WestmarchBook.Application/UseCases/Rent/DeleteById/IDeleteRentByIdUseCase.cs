namespace WestmarchBook.Application.UseCases.Rent.DeleteById;

public interface IDeleteRentByIdUseCase
{
    Task Execute(int id);
}
