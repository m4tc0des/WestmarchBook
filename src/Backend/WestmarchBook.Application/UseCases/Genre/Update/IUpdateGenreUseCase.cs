using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.Genre.Update;

public interface IUpdateGenreUseCase
{
    Task Execute(int id, RequestUpdateGenreJson request);
}
