using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Genre.GetAll;

public interface IGetAllGenresUseCase
{
    Task<IList<ResponseGenreJson>> Execute();
}
