using CommonTestUtilities.ErrorsClassData;
using CommonTestUtilities.Requests;
using Shouldly;
using WestmarchBook.Application.UseCases.Genre;
using WestmarchBook.Exception;

namespace Validators.Tests.Genre;

public class GenreValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = RequestRegisterGenreJsonBuilder.Build();

        var validator = new GenreValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [ClassData(typeof(EmptyNullOrBlankSpace))]
    public void Validate_ShouldBeAnError_When_NameIsEmpty(string name)
    {
        var request = RequestRegisterGenreJsonBuilder.Build();
        request.Name = name;

        var validator = new GenreValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(error =>
        {
            error.Count.ShouldBe(1);
            error.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_GENRE_NAME_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldBeAnError_When_NameExceedsMaxLength()
    {
        var request = RequestRegisterGenreJsonBuilder.Build();
        request.Name = new string('a', 101);

        var validator = new GenreValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(error =>
        {
            error.Count.ShouldBe(1);
            error.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_GENRE_NAME_MAX_LENGTH));
        });
    }
}
