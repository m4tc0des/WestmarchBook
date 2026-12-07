using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Donor;

public class DonorValidator : AbstractValidator<RequestRegisterDonorJson>
{
    public DonorValidator()
    {
        RuleFor(donor => donor.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_DONOR_NAME_REQUIRED)
            .MaximumLength(150)
            .WithMessage(ResourceMessagesException.VALIDATION_DONOR_NAME_MAX_LENGTH);
    }
}
