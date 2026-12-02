using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.Language.Update;

public interface IUpdateLanguageUseCase
{
    Task Execute(int id, RequestUpdateLanguageJson request);
}
