using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.ItemType;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.ItemType.Register;

public class RegisterItemTypeUseCase : IRegisterItemTypeUseCase
{
    private readonly IItemTypeWriteOnlyRepository _itemTypeRepository;
    private readonly IItemTypeReadOnlyRepository _itemTypeReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterItemTypeUseCase(
        IItemTypeWriteOnlyRepository itemTypeRepository,
        IItemTypeReadOnlyRepository itemTypeReadRepository,
        IUnitOfWork unitOfWork)
    {
        _itemTypeRepository = itemTypeRepository;
        _itemTypeReadRepository = itemTypeReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseRegisterItemTypeJson> Execute(RequestRegisterItemTypeJson request)
    {
        await Validate(request);

        var itemType = new Domain.Entities.ItemType
        {
            Name = request.Name.Trim()
        };

        await _itemTypeRepository.Add(itemType);
        await _unitOfWork.Commit();

        return new ResponseRegisterItemTypeJson
        {
            Id = itemType.Id,
            Name = itemType.Name
        };
    }

    private async Task Validate(RequestRegisterItemTypeJson request)
    {
        var result = new ItemTypeValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var exists = await _itemTypeReadRepository.ExistActiveItemTypeWithName(request.Name.Trim());
        if (exists)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ITEM_TYPE_NAME_ALREADY_EXISTS]);
        }
    }
}
