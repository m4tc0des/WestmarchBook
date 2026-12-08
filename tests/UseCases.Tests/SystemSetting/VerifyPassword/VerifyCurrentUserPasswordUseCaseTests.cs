using CommonTestUtilities.Entities;
using CommonTestUtilities.Identity;
using CommonTestUtilities.Security;
using Shouldly;
using System.Net;
using WestmarchBook.Application.UseCases.SystemSetting.VerifyPassword;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace UseCases.Tests.SystemSetting.VerifyPassword;

public class VerifyCurrentUserPasswordUseCaseTests
{
    [Fact]
    public async Task Success_When_PasswordMatchesLoggedUser()
    {
        var (user, password) = UserBuilder.Build();
        var loggedUser = ILoggedUserBuilder.Build(user);
        var passwordHasher = new IPasswordHasherBuilder().VerifyPassword(password).Build();
        var useCase = new VerifyCurrentUserPasswordUseCase(loggedUser, passwordHasher);

        await Should.NotThrowAsync(() => useCase.Execute(new RequestVerifyCurrentUserPasswordJson
        {
            Password = password
        }));
    }

    [Fact]
    public async Task Error_When_PasswordIsEmpty()
    {
        var (user, _) = UserBuilder.Build();
        var loggedUser = ILoggedUserBuilder.Build(user);
        var passwordHasher = new IPasswordHasherBuilder().Build();
        var useCase = new VerifyCurrentUserPasswordUseCase(loggedUser, passwordHasher);

        var exception = await useCase.Execute(new RequestVerifyCurrentUserPasswordJson
        {
            Password = string.Empty
        }).ShouldThrowAsync<ErrorOnValidationException>();

        exception.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
        exception.GetErrorMessage().ShouldContain(ResourceMessagesException.VALIDATION_PASSWORD_REQUIRED);
    }

    [Fact]
    public async Task Error_When_PasswordIsIncorrect()
    {
        var (user, password) = UserBuilder.Build();
        var loggedUser = ILoggedUserBuilder.Build(user);
        var passwordHasher = new IPasswordHasherBuilder().VerifyPassword(password).Build();
        var useCase = new VerifyCurrentUserPasswordUseCase(loggedUser, passwordHasher);

        var exception = await useCase.Execute(new RequestVerifyCurrentUserPasswordJson
        {
            Password = "WrongPassword@123"
        }).ShouldThrowAsync<ErrorOnValidationException>();

        exception.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
        exception.GetErrorMessage().ShouldContain(ResourceMessagesException.VALIDATION_PASSWORD_INCORRECT);
    }

    [Fact]
    public async Task Error_When_LoggedUserHasNoLocalPassword()
    {
        var (user, _) = UserBuilder.Build();
        user.Password = string.Empty;
        var loggedUser = ILoggedUserBuilder.Build(user);
        var passwordHasher = new IPasswordHasherBuilder().Build();
        var useCase = new VerifyCurrentUserPasswordUseCase(loggedUser, passwordHasher);

        var exception = await useCase.Execute(new RequestVerifyCurrentUserPasswordJson
        {
            Password = "AnyPassword@123"
        }).ShouldThrowAsync<ErrorOnValidationException>();

        exception.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
        exception.GetErrorMessage().ShouldContain(ResourceMessagesException.VALIDATION_USER_LOCAL_PASSWORD_NOT_SET);
    }
}
