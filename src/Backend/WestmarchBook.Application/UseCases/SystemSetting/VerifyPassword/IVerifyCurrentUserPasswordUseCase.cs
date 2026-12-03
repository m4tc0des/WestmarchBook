using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.SystemSetting.VerifyPassword;

public interface IVerifyCurrentUserPasswordUseCase
{
    Task Execute(RequestVerifyCurrentUserPasswordJson request);
}
