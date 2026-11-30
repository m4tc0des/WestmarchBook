using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.Genre.Update;

public interface IUpdateGenreUseCase
{
    Task Execute(long id, RequestUpdateGenreJson request);
}
