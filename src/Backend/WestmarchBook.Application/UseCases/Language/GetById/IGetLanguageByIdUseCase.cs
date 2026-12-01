using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Language.GetById;

public interface IGetLanguageByIdUseCase
{
    Task<ResponseLanguageJson> Execute(int id);
}
