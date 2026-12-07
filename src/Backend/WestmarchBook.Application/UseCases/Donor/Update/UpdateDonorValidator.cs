using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Donor.Update;

public class UpdateDonorValidator : AbstractValidator<RequestUpdateDonorJson>
{
    public UpdateDonorValidator()
    {
        RuleFor(donor => donor.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_DONOR_NAME_REQUIRED)
            .MaximumLength(150)
            .WithMessage(ResourceMessagesException.VALIDATION_DONOR_NAME_MAX_LENGTH);
    }
}
