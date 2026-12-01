using FluentValidation;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;

namespace WestmarchBook.Application.UseCases.ItemType.Update;

public class UpdateItemTypeValidator : AbstractValidator<RequestUpdateItemTypeJson>
{
    public UpdateItemTypeValidator()
    {
        RuleFor(itemType => itemType.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_ITEM_TYPE_NAME_REQUIRED)
            .MaximumLength(50)
            .WithMessage(ResourceMessagesException.VALIDATION_ITEM_TYPE_NAME_MAX_LENGTH);
    }
}
