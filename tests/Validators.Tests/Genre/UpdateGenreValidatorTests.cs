using CommonTestUtilities.ErrorsClassData;
using CommonTestUtilities.Requests;
using Shouldly;
using WestmarchBook.Application.UseCases.Genre.Update;
using WestmarchBook.Exception;

namespace Validators.Tests.Genre;

public class UpdateGenreValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = RequestUpdateGenreJsonBuilder.Build();

        var validator = new UpdateGenreValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [ClassData(typeof(EmptyNullOrBlankSpace))]
    public void Validate_ShouldBeAnError_When_NameIsEmpty(string name)
    {
        var request = RequestUpdateGenreJsonBuilder.Build();
        request.Name = name;

        var validator = new UpdateGenreValidator();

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
        var request = RequestUpdateGenreJsonBuilder.Build();
        request.Name = new string('a', 101);

        var validator = new UpdateGenreValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(error =>
        {
            error.Count.ShouldBe(1);
            error.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_GENRE_NAME_MAX_LENGTH));
        });
    }
}
