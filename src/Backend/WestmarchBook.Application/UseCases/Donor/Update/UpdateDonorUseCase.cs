using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Donor;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Donor.Update;

public class UpdateDonorUseCase : IUpdateDonorUseCase
{
    private readonly IDonorUpdateOnlyRepository _donorUpdateRepository;
    private readonly IDonorReadOnlyRepository _donorReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDonorUseCase(
        IDonorUpdateOnlyRepository donorUpdateRepository,
        IDonorReadOnlyRepository donorReadRepository,
        IUnitOfWork unitOfWork)
    {
        _donorUpdateRepository = donorUpdateRepository;
        _donorReadRepository = donorReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id, RequestUpdateDonorJson request)
    {
        var donor = await _donorUpdateRepository.GetById(id);

        if (donor is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_DONOR_NOT_FOUND);
        }

        await ValidateAndThrowOnFailures(id, request);

        donor.Name = request.Name.Trim();

        _donorUpdateRepository.Update(donor);

        await _unitOfWork.Commit();
    }

    private async Task ValidateAndThrowOnFailures(int currentDonorId, RequestUpdateDonorJson request)
    {
        var result = new UpdateDonorValidator().Validate(request);

        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var existsDonorWithSameName = await _donorReadRepository.ExistActiveDonorWithName(request.Name.Trim(), currentDonorId);
        if (existsDonorWithSameName)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_DONOR_NAME_ALREADY_EXISTS]);
        }
    }
}
