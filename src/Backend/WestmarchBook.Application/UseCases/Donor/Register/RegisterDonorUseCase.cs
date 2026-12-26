using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Donor;
using WestmarchBook.Domain.Services.Concurrency;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Donor.Register;

public class RegisterDonorUseCase : IRegisterDonorUseCase
{
    private readonly IDonorWriteOnlyRepository _donorWriteRepository;
    private readonly IDonorReadOnlyRepository _donorReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConcurrencyLockService _concurrencyLock;

    public RegisterDonorUseCase(
        IDonorWriteOnlyRepository donorWriteRepository,
        IDonorReadOnlyRepository donorReadRepository,
        IUnitOfWork unitOfWork,
        IConcurrencyLockService? concurrencyLock = null)
    {
        _donorWriteRepository = donorWriteRepository;
        _donorReadRepository = donorReadRepository;
        _unitOfWork = unitOfWork;
        _concurrencyLock = concurrencyLock ?? NoOpConcurrencyLockService.Instance;
    }

    public async Task<ResponseRegisterDonorJson> Execute(RequestRegisterDonorJson request)
    {
        await using var _ = await _concurrencyLock.AcquireLockAsync("wb:catalog");
        await Validate(request);

        var donor = new Domain.Entities.Donor
        {
            Name = request.Name.Trim()
        };

        await _donorWriteRepository.Add(donor);
        await _unitOfWork.Commit();

        return new ResponseRegisterDonorJson
        {
            Id = donor.Id,
            Name = donor.Name
        };
    }

    private async Task Validate(RequestRegisterDonorJson request)
    {
        var result = new DonorValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var donorExists = await _donorReadRepository.ExistActiveDonorWithName(request.Name.Trim());
        if (donorExists)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_DONOR_NAME_ALREADY_EXISTS]);
        }
    }
}
