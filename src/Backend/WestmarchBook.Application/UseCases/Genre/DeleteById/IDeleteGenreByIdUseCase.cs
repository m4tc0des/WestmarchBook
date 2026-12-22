namespace WestmarchBook.Application.UseCases.Genre.DeleteById;

public interface IDeleteGenreByIdUseCase
{
    Task Execute(int id);
}
