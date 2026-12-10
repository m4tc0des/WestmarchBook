using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Language.Register;

public interface IRegisterLanguageUseCase
{
    Task<ResponseRegisterLanguageJson> Execute(RequestRegisterLanguageJson request);
}
