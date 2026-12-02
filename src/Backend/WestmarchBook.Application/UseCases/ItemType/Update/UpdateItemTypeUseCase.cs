using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.ItemType;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.ItemType.Update;

public class UpdateItemTypeUseCase : IUpdateItemTypeUseCase
{
    private readonly IItemTypeUpdateOnlyRepository _itemTypeUpdateRepository;
    private readonly IItemTypeReadOnlyRepository _itemTypeReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateItemTypeUseCase(
        IItemTypeUpdateOnlyRepository itemTypeUpdateRepository,
        IItemTypeReadOnlyRepository itemTypeReadRepository,
        IUnitOfWork unitOfWork)
    {
        _itemTypeUpdateRepository = itemTypeUpdateRepository;
        _itemTypeReadRepository = itemTypeReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id, RequestUpdateItemTypeJson request)
    {
        var itemType = await _itemTypeUpdateRepository.GetById(id);
        if (itemType is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_ITEM_TYPE_NOT_FOUND);
        }

        await ValidateAndThrowOnFailures(id, request);

        itemType.Name = request.Name.Trim();

        _itemTypeUpdateRepository.Update(itemType);
        await _unitOfWork.Commit();
    }

    private async Task ValidateAndThrowOnFailures(int currentItemTypeId, RequestUpdateItemTypeJson request)
    {
        var result = new UpdateItemTypeValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var exists = await _itemTypeReadRepository.ExistActiveItemTypeWithName(request.Name.Trim(), currentItemTypeId);
        if (exists)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ITEM_TYPE_NAME_ALREADY_EXISTS]);
        }
    }
}
