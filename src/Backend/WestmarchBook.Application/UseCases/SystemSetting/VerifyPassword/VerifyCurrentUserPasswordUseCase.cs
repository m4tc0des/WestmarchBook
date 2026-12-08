using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Identity;
using WestmarchBook.Domain.Security.PasswordHashing;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.SystemSetting.VerifyPassword;

public class VerifyCurrentUserPasswordUseCase : IVerifyCurrentUserPasswordUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IPasswordHasher _passwordHasher;

    public VerifyCurrentUserPasswordUseCase(
        ILoggedUser loggedUser,
        IPasswordHasher passwordHasher)
    {
        _loggedUser = loggedUser;
        _passwordHasher = passwordHasher;
    }

    public async Task Execute(RequestVerifyCurrentUserPasswordJson request)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_PASSWORD_REQUIRED]);
        }

        var loggedUser = await _loggedUser.GetProfile();

        if (string.IsNullOrWhiteSpace(loggedUser.Password))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_USER_LOCAL_PASSWORD_NOT_SET]);
        }

        if (_passwordHasher.VerifyPassword(request.Password, loggedUser.Password) == false)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_PASSWORD_INCORRECT]);
        }
    }
}
