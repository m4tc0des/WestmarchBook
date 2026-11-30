using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Genre.GetById;

public interface IGetGenreByIdUseCase
{
    Task<ResponseGenreJson> Execute(long id);
}
