using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Language.GetAll;

public interface IGetAllLanguagesUseCase
{
    Task<IList<ResponseLanguageJson>> Execute();
}
