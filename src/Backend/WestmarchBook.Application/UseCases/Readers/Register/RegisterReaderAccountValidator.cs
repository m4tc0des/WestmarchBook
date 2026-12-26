using FluentValidation;
using WestmarchBook.Application.UseCases.Shared.Validators;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.Readers.Register;

public class RegisterReaderAccountValidator : AbstractValidator<RequestRegisterReaderJson>
{
    public RegisterReaderAccountValidator()
    {
        RuleFor(reader => reader.FullName)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_READER_FULLNAME_REQUIRED);

        RuleFor(reader => reader.Email).OptionalEmailRule();

        RuleFor(reader => reader.Phone).PhoneRule();

        RuleFor(reader => reader.CpfNumber).OptionalCpfRule();

        RuleFor(reader => reader.RgNumber).OptionalRgRule();

        RuleFor(reader => reader.Address)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage(ResourceMessagesException.VALIDATION_READER_ADDRESS_REQUIRED)
            .SetValidator(new AddressValidator());
    }
}
