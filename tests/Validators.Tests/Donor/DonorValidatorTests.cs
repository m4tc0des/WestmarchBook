using CommonTestUtilities.ErrorsClassData;
using Shouldly;
using WestmarchBook.Application.UseCases.Donor;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace Validators.Tests.Donor;

public class DonorValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = new RequestRegisterDonorJson { Name = "Biblioteca Central" };
        var result = new DonorValidator().Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [ClassData(typeof(EmptyNullOrBlankSpace))]
    public void Validate_ShouldBeError_When_NameIsEmpty(string name)
    {
        var request = new RequestRegisterDonorJson { Name = name };
        var result = new DonorValidator().Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.ErrorMessage == ResourceMessagesException.VALIDATION_DONOR_NAME_REQUIRED);
    }

    [Fact]
    public void Validate_ShouldBeError_When_NameExceedsMaxLength()
    {
        var request = new RequestRegisterDonorJson { Name = new string('a', 151) };
        var result = new DonorValidator().Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.ErrorMessage == ResourceMessagesException.VALIDATION_DONOR_NAME_MAX_LENGTH);
    }
}
