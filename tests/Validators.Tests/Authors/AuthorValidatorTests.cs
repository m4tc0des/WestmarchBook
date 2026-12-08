using CommonTestUtilities.ErrorsClassData;
using CommonTestUtilities.Requests;
using Shouldly;
using WestmarchBook.Application.UseCases.Author;
using WestmarchBook.Exception;

namespace Validators.Tests.Authors;

public class AuthorValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = RequestRegisterAuthorJsonBuilder.Build();

        var validator = new AuthorValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [ClassData(typeof(EmptyNullOrBlankSpace))]
    public void Validate_ShouldBeAnError_When_NameIsEmpty(string name)
    {
        var request = RequestRegisterAuthorJsonBuilder.Build();

        request.Name = name;

        var validator = new AuthorValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();

        result.Errors.ShouldSatisfyAllConditions(error =>
        {
            error.Count.ShouldBe(1);
            error.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_AUTHOR_NAME_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldBeAnError_When_NameExceedsMaxLength()
    {
        var request = RequestRegisterAuthorJsonBuilder.Build();

        request.Name = new string('a', 101);

        var validator = new AuthorValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();

        result.Errors.ShouldSatisfyAllConditions(error =>
        {
            error.Count.ShouldBe(1);
            error.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_AUTHOR_NAME_MAX_LENGTH));
        });
    }
}
